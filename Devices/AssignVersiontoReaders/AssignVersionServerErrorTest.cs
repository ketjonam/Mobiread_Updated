using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Devices.AssignVersiontoReadersTests
{
    [TestFixture]
    public class AssignVersionServerErrorTest : BasePage
    {
        [Test]
        public void AssignVersionToReaders_Login_Should_Show_Server_Error_When_Credentials_Are_Invalid()
        {
            TestLogger.Step("Assign Version to Readers server error test started.");

            var login = new LoginPage(driver);
            login.PerformLogin("invalid.user", "wrong-password", rememberMe: false);

            TestLogger.Step("Validating authentication/server error for Assign Version to Readers module.");
            AuthenticationErrorAssert.AssertInvalidCredentialsShowError(driver, "Assign Version to Readers module");
        }

        [TestCase(500, "Internal Server Error")]
        [TestCase(503, "Service Unavailable")]
        [TestCase(504, "Gateway Timeout")]
        [TestCase(408, "Request Timeout")]
        public void AssignVersionServerErrorTest_Should_Show_HTTP_Server_Error_Page(int statusCode, string statusLabel)
        {
            TestLogger.Step("Simulating HTTP " + statusCode + " - " + statusLabel + " for Assign Version module.");
            ServerErrorScenarioAssert.AssertKnownServerErrorStatus(driver, statusCode, "Assign Version module");
        }

    }
}
