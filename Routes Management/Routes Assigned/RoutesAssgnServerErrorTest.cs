using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Test.RoutesAssgnTests
{
    [TestFixture]
    public class RoutesAssgnServerErrorTest : BasePage
    {
        [Test]
        public void RoutesAssigned_Login_Should_Show_Server_Error_When_Credentials_Are_Invalid()
        {
            TestLogger.Step("Routes Assigned server error test started.");

            var login = new LoginPage(driver);
            login.PerformLogin("invalid.user", "wrong-password", rememberMe: false);

            TestLogger.Step("Validating authentication/server error for Routes Assigned module.");
            AuthenticationErrorAssert.AssertInvalidCredentialsShowError(driver, "Routes Assigned module");
        }

        [TestCase(500, "Internal Server Error")]
        [TestCase(503, "Service Unavailable")]
        [TestCase(504, "Gateway Timeout")]
        [TestCase(408, "Request Timeout")]
        public void RoutesAssgnServerErrorTest_Should_Show_HTTP_Server_Error_Page(int statusCode, string statusLabel)
        {
            TestLogger.Step("Simulating HTTP " + statusCode + " - " + statusLabel + " for Routes Assigned module.");
            ServerErrorScenarioAssert.AssertKnownServerErrorStatus(driver, statusCode, "Routes Assigned module");
        }

    }
}
