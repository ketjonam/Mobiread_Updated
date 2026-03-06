using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.AnomalyTests
{
    [TestFixture]
    public class AnomalyServerErrorTest : BasePage
    {
        [Test]
        public void Anomalies_Login_Should_Show_Server_Error_When_Credentials_Are_Invalid()
        {
            TestLogger.Step("Anomalies server error test started.");

            var login = new LoginPage(driver);
            login.PerformLogin("invalid.user", "wrong-password", rememberMe: false);

            TestLogger.Step("Validating authentication/server error for Anomalies module.");
            AuthenticationErrorAssert.AssertInvalidCredentialsShowError(driver, "Anomalies module");
        }

        [TestCase(500, "Internal Server Error")]
        [TestCase(503, "Service Unavailable")]
        [TestCase(504, "Gateway Timeout")]
        [TestCase(408, "Request Timeout")]
        public void AnomalyServerErrorTest_Should_Show_HTTP_Server_Error_Page(int statusCode, string statusLabel)
        {
            TestLogger.Step("Simulating HTTP " + statusCode + " - " + statusLabel + " for Anomalies module.");
            ServerErrorScenarioAssert.AssertKnownServerErrorStatus(driver, statusCode, "Anomalies module");
        }

    }
}
