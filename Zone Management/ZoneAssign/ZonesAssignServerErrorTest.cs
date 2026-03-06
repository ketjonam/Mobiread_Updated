using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Test.ZonesAssignTests
{
    [TestFixture]
    public class ZonesAssignServerErrorTest : BasePage
    {
        [Test]
        public void ZoneAssign_Login_Should_Show_Server_Error_When_Credentials_Are_Invalid()
        {
            TestLogger.Step("Zone Assign server error test started.");

            var login = new LoginPage(driver);
            login.PerformLogin("invalid.user", "wrong-password", rememberMe: false);

            TestLogger.Step("Validating authentication/server error for Zone Assign module.");
            AuthenticationErrorAssert.AssertInvalidCredentialsShowError(driver, "Zone Assign module");
        }

        [TestCase(500, "Internal Server Error")]
        [TestCase(503, "Service Unavailable")]
        [TestCase(504, "Gateway Timeout")]
        [TestCase(408, "Request Timeout")]
        public void ZonesAssignServerErrorTest_Should_Show_HTTP_Server_Error_Page(int statusCode, string statusLabel)
        {
            TestLogger.Step("Simulating HTTP " + statusCode + " - " + statusLabel + " for Zone Assign module.");
            ServerErrorScenarioAssert.AssertKnownServerErrorStatus(driver, statusCode, "Zone Assign module");
        }

    }
}
