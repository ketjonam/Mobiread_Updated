using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Devices.AppVersionTests
{
    [TestFixture]
    public class AppVersionServerErrorTest : BasePage
    {
        [Test]
        public void AppVersion_Login_Should_Show_Server_Error_When_Credentials_Are_Invalid()
        {
            TestLogger.Step("App Version server error test started.");

            var login = new LoginPage(driver);
            login.PerformLogin("invalid.user", "wrong-password", rememberMe: false);

            TestLogger.Step("Validating authentication/server error for App Version module.");
            AuthenticationErrorAssert.AssertInvalidCredentialsShowError(driver, "App Version module");
        }

        [TestCase(500, "Internal Server Error")]
        [TestCase(503, "Service Unavailable")]
        [TestCase(504, "Gateway Timeout")]
        [TestCase(408, "Request Timeout")]
        public void AppVersionServerErrorTest_Should_Show_HTTP_Server_Error_Page(int statusCode, string statusLabel)
        {
            TestLogger.Step("Simulating HTTP " + statusCode + " - " + statusLabel + " for App Version module.");
            ServerErrorScenarioAssert.AssertKnownServerErrorStatus(driver, statusCode, "App Version module");
        }

    }
}
