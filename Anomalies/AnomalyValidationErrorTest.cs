using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.AnomalyTests
{
    [TestFixture]
    public class AnomalyValidationErrorTest : BasePage
    {
        [Test]
        public void AnomalyValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Anomalies module validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Anomalies module.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Anomalies module");
        }
    }
}
