using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PushbulletSharp.Tests
{
    public abstract class EncryptionTestBase
    {
        public PushbulletClient Client { get; set; }
        public string ApiKey { get; set; }

        [TestInitialize]
        public void TestInit()
        {
            ApiKey = Environment.GetEnvironmentVariable("PUSHBULLET_TEST_API_KEY");
            if (string.IsNullOrEmpty(ApiKey))
            {
                Assert.Inconclusive("Set PUSHBULLET_TEST_API_KEY to run the tests that call the Pushbullet API.");
            }

            Client = new PushbulletClient(ApiKey, "--YOUR-ENCRYPTION-PASSWORD--", TimeZoneInfo.Local);

            //Optional pass in your timezone
            //Client = new PushbulletClient(ApiKey, TimeZoneInfo.Local);

            //Or pass in a specific timezone
            //Client = new PushbulletClient(ApiKey, "password", TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"));
        }
    }
}