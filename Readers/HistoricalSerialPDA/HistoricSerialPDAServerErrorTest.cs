using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Readers.HistoricalSerialPDATests
{
    [TestFixture]
    public class HistoricSerialPDAServerErrorTest : BasePage
    {
        [Test]
        public void HistoricalSerialPda_Login_Should_Show_Server_Error_When_Credentials_Are_Invalid()
        {
            TestLogger.Step("Historical Serial PDA server error test started.");

            var login = new LoginPage(driver);
            login.PerformLogin("invalid.user", "wrong-password", rememberMe: false);

            TestLogger.Step("Validating authentication/server error for Historical Serial PDA module.");
            AuthenticationErrorAssert.AssertInvalidCredentialsShowError(driver, "Historical Serial PDA module");
        }

        [TestCase(500, "Internal Server Error")]
        [TestCase(503, "Service Unavailable")]
        [TestCase(504, "Gateway Timeout")]
        [TestCase(408, "Request Timeout")]
        public void HistoricSerialPDAServerErrorTest_Should_Show_HTTP_Server_Error_Page(int statusCode, string statusLabel)
        {
            TestLogger.Step("Simulating HTTP " + statusCode + " - " + statusLabel + " for Historic Serial PDA module.");
            ServerErrorScenarioAssert.AssertKnownServerErrorStatus(driver, statusCode, "Historic Serial PDA module");
        }

    }
}
