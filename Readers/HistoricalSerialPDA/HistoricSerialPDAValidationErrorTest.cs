using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Readers.HistoricalSerialPDATests
{
    [TestFixture]
    public class HistoricSerialPDAValidationErrorTest : BasePage
    {
        [Test]
        public void HistoricSerialPDAValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Historic Serial PDA module validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Historic Serial PDA module.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Historic Serial PDA module");
        }
    }
}
