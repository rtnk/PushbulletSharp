// Scenariusz S2: kod użytkownika napisany pod API z bazowego SHA. Tylko się kompiluje; Main nie woła klienta.
using System;
using System.IO;
using PushbulletSharp;
using PushbulletSharp.Encryption;
using PushbulletSharp.Filters;
using PushbulletSharp.Models.Requests;
using PushbulletSharp.Models.Requests.Ephemerals;
using PushbulletSharp.Models.Responses;

public static class Program
{
    public static void Main() { Console.WriteLine("OK"); }

    public static void Constructors(TimeZoneInfo tz)
    {
        new PushbulletClient("t");
        new PushbulletClient("t", TimeZoneInfo.Local);
        new PushbulletClient("t", tz);
        new PushbulletClient("t", null);
        new PushbulletClient("t", null, null);
        new PushbulletClient("t", null, tz);
        new PushbulletClient("t", timeZoneInfo: null);
        new PushbulletClient(accessToken: "t", timeZoneInfo: tz);
        new PushbulletClient("t", "haslo");
        new PushbulletClient("t", "haslo", tz);
        new PushbulletClient("t", "haslo", null);
        new PushbulletClient("t", "haslo", default);
        new PushbulletClient("t", "haslo", timeZoneInfo: null);
        new PushbulletClient(accessToken: "t", encryptionPassword: "haslo", timeZoneInfo: null);
        Func<string, TimeZoneInfo, PushbulletClient> f = (a, b) => new PushbulletClient(a, b);
    }

    public static void Calls(PushbulletClient c, Stream s)
    {
        c.AccessToken = c.EncryptionKey;
        User u = c.CurrentUsersInformation();
        UserDevices d = c.CurrentUsersDevices(true);
        PushResponse p = c.PushNote(new PushNoteRequest { Title = "t", Body = "b", Email = u.Email });
        p = c.PushNote(new PushNoteRequest(), ignoreEmptyFields: true);
        p = c.PushLink(new PushLinkRequest { Title = "t", Url = "u" });
        p = c.PushFile(new PushFileRequest { FileName = "f", FileType = "x", FileStream = s });
        PushResponseContainer l = c.GetPushes(new PushResponseFilter { Limit = 1, Active = true, IncludeTypes = new[] { PushResponseType.Note } });
        l = c.GetPushes(new PushResponseFilter(l.Cursor));
        UserChats ch = c.CurrentUsersChats();
        UserContacts co = c.CurrentUsersContacts(showActiveOnly: true);
        UserSubscriptions su = c.CurrentUsersSubscriptions();
        Channel info = c.GetChannelInformation("x");
        OAuthTokenResponse o = c.RequestToken(new OAuthTokenRequest());
        string e = c.PushEphemeral("{}", true) + c.PushEphemeral(new SMSEphemeral());
        var w = c.ProcessStreamResponse("{}");
        e = EncryptionUtility.DecryptMessage(EncryptionUtility.EncryptMessage("m", EncryptionUtility.GenerateKey("i", "p")), "k");
        e = u.ToJson(); u = e.JsonToOjbect<User>();
        e = PushbulletConstants.StatusCodeExceptions.TooManyRequests;
    }
}
