using Microsoft.VisualStudio.TestTools.UnitTesting;
using PushbulletSharp.Filters;
using PushbulletSharp.Models.Requests;
using PushbulletSharp.Models.Responses;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PushbulletSharp.Tests
{
    /// <summary>
    /// Offline tests of a client with a supplied HttpClient. Nothing here touches the network.
    /// </summary>
    [TestClass]
    public class HttpClientTests
    {
        private const string PushJson = "{\"iden\":\"p1\",\"type\":\"note\",\"active\":true,\"title\":\"Title\",\"body\":\"Body\",\"created\":1399253701.9746}";

        private const string UploadRequestJson = "{\"file_type\":\"text/plain\",\"file_name\":\"a.txt\",\"file_url\":\"https://files.example.invalid/a.txt\","
            + "\"upload_url\":\"https://upload.example.invalid/bucket\",\"data\":{\"awsaccesskeyid\":\"id\",\"acl\":\"public-read\","
            + "\"key\":\"k/a.txt\",\"signature\":\"sig\",\"policy\":\"pol\"}}";

        private StubHandler _handler;
        private HttpClient _httpClient;
        private PushbulletClient _client;

        [TestInitialize]
        public void TestInit()
        {
            _handler = new StubHandler();
            _httpClient = new HttpClient(_handler);
            _client = PushbulletClient.Create("test-token", _httpClient);
        }


        [TestMethod]
        public void PushNoteUsesSuppliedClient()
        {
            _handler.Enqueue(HttpStatusCode.OK, PushJson);

            PushResponse response = _client.PushNote(Note());

            Assert.AreEqual("p1", response.Iden);
            Assert.AreEqual(PushResponseType.Note, response.Type);
            Assert.AreEqual(1, _handler.Requests.Count);
            RecordedRequest request = _handler.Requests[0];
            Assert.AreEqual(HttpMethod.Post, request.Method);
            Assert.AreEqual("https://api.pushbullet.com/v2/pushes", request.Url);
            Assert.AreEqual("Bearer test-token", request.Authorization);
            Assert.AreEqual("application/json; charset=utf-8", request.ContentType);
            StringAssert.Contains(request.Body, "\"type\":\"note\"");
            StringAssert.Contains(request.Body, "\"title\":\"Title\"");
        }


        [TestMethod]
        public void GetPushesReturnsPushesAndCursor()
        {
            _handler.Enqueue(HttpStatusCode.OK, "{\"pushes\":[" + PushJson + "," + PushJson + "],\"cursor\":\"cur\"}");

            PushResponseContainer response = _client.GetPushes(new PushResponseFilter { Limit = 2 });

            Assert.AreEqual(2, response.Pushes.Count);
            Assert.AreEqual("cur", response.Cursor);
            Assert.AreEqual(HttpMethod.Get, _handler.Requests[0].Method);
            Assert.AreEqual("https://api.pushbullet.com/v2/pushes?limit=2", _handler.Requests[0].Url);
            Assert.AreEqual("Bearer test-token", _handler.Requests[0].Authorization);
        }


        [TestMethod]
        public void UnsubscribeUsesSuppliedClient()
        {
            _handler.Enqueue(HttpStatusCode.OK, "{}");

            _client.UnsubscribeFromChannel("s1");

            Assert.AreEqual(HttpMethod.Delete, _handler.Requests[0].Method);
            Assert.AreEqual("https://api.pushbullet.com/v2/subscriptions/s1", _handler.Requests[0].Url);
            Assert.AreEqual("Bearer test-token", _handler.Requests[0].Authorization);
        }


        [TestMethod]
        public void RequestTokenUsesSuppliedClient()
        {
            _handler.Enqueue(HttpStatusCode.OK, "{\"token_type\":\"Bearer\",\"access_token\":\"new-token\"}");

            OAuthTokenResponse response = _client.RequestToken(new OAuthTokenRequest { ClientId = "id", ClientSecret = "secret", Code = "code" });

            Assert.AreEqual("new-token", response.AccessToken);
            Assert.AreEqual(HttpMethod.Post, _handler.Requests[0].Method);
            Assert.AreEqual("https://api.pushbullet.com/oauth2/token", _handler.Requests[0].Url);
            Assert.AreEqual("application/x-www-form-urlencoded", _handler.Requests[0].ContentType);
        }


        [TestMethod]
        public void PushFileSendsAllRequestsThroughSuppliedClient()
        {
            _handler.Enqueue(HttpStatusCode.OK, UploadRequestJson);
            _handler.Enqueue(HttpStatusCode.NoContent, string.Empty);
            _handler.Enqueue(HttpStatusCode.OK, PushJson);

            PushResponse response = PushFile();

            Assert.AreEqual("p1", response.Iden);
            Assert.AreEqual(3, _handler.Requests.Count);
            Assert.AreEqual("https://api.pushbullet.com/v2/upload-request", _handler.Requests[0].Url);
            Assert.AreEqual(HttpMethod.Post, _handler.Requests[1].Method);
            Assert.AreEqual("https://upload.example.invalid/bucket", _handler.Requests[1].Url);
            Assert.IsNull(_handler.Requests[1].Authorization);
            StringAssert.Contains(_handler.Requests[1].Body, "file content");
            Assert.AreEqual("https://api.pushbullet.com/v2/pushes", _handler.Requests[2].Url);
            StringAssert.Contains(_handler.Requests[2].Body, "files.example.invalid");

            // The supplied client must not have been disposed by the upload.
            _handler.Enqueue(HttpStatusCode.OK, PushJson);
            Assert.AreEqual("p1", _client.PushNote(Note()).Iden);
        }


        [TestMethod]
        public void PushFileThrowsUploadResponseContent()
        {
            _handler.Enqueue(HttpStatusCode.OK, UploadRequestJson);
            _handler.Enqueue(HttpStatusCode.Forbidden, "<Error>denied</Error>");

            Exception exception = Assert.ThrowsExactly<Exception>(() => PushFile());

            Assert.AreEqual("<Error>denied</Error>", exception.Message);
            Assert.AreEqual(2, _handler.Requests.Count);
        }


        [TestMethod]
        public void UnauthorizedThrowsHttpRequestException()
        {
            _handler.Enqueue(HttpStatusCode.Unauthorized, string.Empty);

            HttpRequestException exception = Assert.ThrowsExactly<HttpRequestException>(() => _client.PushNote(Note()));

            Assert.AreEqual(PushbulletConstants.StatusCodeExceptions.Unauthorized, exception.Message);
        }


        [TestMethod]
        public void TooManyRequestsThrowsHttpRequestException()
        {
            _handler.Enqueue((HttpStatusCode)429, string.Empty);

            HttpRequestException exception = Assert.ThrowsExactly<HttpRequestException>(() => _client.PushNote(Note()));

            Assert.AreEqual(PushbulletConstants.StatusCodeExceptions.TooManyRequests, exception.Message);
        }


        [TestMethod]
        public void TransportErrorThrowsAggregateException()
        {
            // Nothing is queued, so the handler fails the way a broken connection does.
            AggregateException exception = Assert.ThrowsExactly<AggregateException>(() => _client.PushNote(Note()));

            Assert.IsInstanceOfType<HttpRequestException>(exception.InnerException);
        }


        [TestMethod]
        public void EncryptionPasswordCreatesKeyThroughSuppliedClient()
        {
            // The user_iden, password and key are from PushBullet's API doc
            _handler.Enqueue(HttpStatusCode.OK, "{\"iden\":\"up0snaKOsn\"}");

            PushbulletClient client = PushbulletClient.Create("test-token", _httpClient, encryptionPassword: "hunter2");

            Assert.AreEqual("1sW28zp7CWv5TtGjlQpDHHG4Cbr9v36fG5o4f74LsKg=", client.EncryptionKey);
            Assert.AreEqual("https://api.pushbullet.com/v2/users/me", _handler.Requests[0].Url);
        }


        [TestMethod]
        public void BlankEncryptionPasswordThrows()
        {
            ArgumentNullException exception = Assert.ThrowsExactly<ArgumentNullException>(
                () => PushbulletClient.Create("test-token", _httpClient, encryptionPassword: " "));

            Assert.AreEqual("encryptionPassword", exception.ParamName);
            Assert.AreEqual(0, _handler.Requests.Count);
        }


        [TestMethod]
        public void NullHttpClientThrows()
        {
            ArgumentNullException exception = Assert.ThrowsExactly<ArgumentNullException>(
                () => PushbulletClient.Create("test-token", (HttpClient)null));

            Assert.AreEqual("httpClient", exception.ParamName);
        }


        private static PushNoteRequest Note()
        {
            return new PushNoteRequest { Title = "Title", Body = "Body" };
        }


        private PushResponse PushFile()
        {
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes("file content")))
            {
                return _client.PushFile(new PushFileRequest { FileName = "a.txt", FileType = "text/plain", FileStream = stream });
            }
        }


        private class RecordedRequest
        {
            public HttpMethod Method { get; set; }
            public string Url { get; set; }
            public string Authorization { get; set; }
            public string ContentType { get; set; }
            public string Body { get; set; }
        }


        private class StubHandler : HttpMessageHandler
        {
            private readonly Queue<HttpResponseMessage> _responses = new Queue<HttpResponseMessage>();

            public List<RecordedRequest> Requests { get; } = new List<RecordedRequest>();

            public void Enqueue(HttpStatusCode statusCode, string content)
            {
                _responses.Enqueue(new HttpResponseMessage(statusCode) { Content = new StringContent(content) });
            }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Requests.Add(new RecordedRequest
                {
                    Method = request.Method,
                    Url = request.RequestUri.AbsoluteUri,
                    Authorization = request.Headers.Authorization?.ToString(),
                    ContentType = request.Content?.Headers.ContentType?.ToString(),
                    Body = request.Content == null ? null : await request.Content.ReadAsStringAsync()
                });

                if (_responses.Count == 0)
                {
                    throw new HttpRequestException("No connection.");
                }

                return _responses.Dequeue();
            }
        }
    }
}
