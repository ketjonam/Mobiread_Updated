using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Readers.ReadersListTest
{
    [TestFixture]
    public class ReaderListServerErrorTest : BasePage
    {
        [Test]
        public void ReadersList_Login_Should_Show_Server_Error_When_Credentials_Are_Invalid()
        {
            TestLogger.Step("Readers List server error test started.");

            var login = new LoginPage(driver);
            login.PerformLogin("invalid.user", "wrong-password", rememberMe: false);

            TestLogger.Step("Validating authentication/server error for Readers List module.");
            AuthenticationErrorAssert.AssertInvalidCredentialsShowError(driver, "Readers List module");
        }

        [TestCase(500, "Internal Server Error")]
        [TestCase(503, "Service Unavailable")]
        [TestCase(504, "Gateway Timeout")]
        [TestCase(408, "Request Timeout")]
        public void ReaderListServerErrorTest_Should_Show_HTTP_Server_Error_Page(int statusCode, string statusLabel)
        {
            TestLogger.Step("Simulating HTTP " + statusCode + " - " + statusLabel + " for Readers List module.");
            ServerErrorScenarioAssert.AssertKnownServerErrorStatus(driver, statusCode, "Readers List module");
        }

    }
}
