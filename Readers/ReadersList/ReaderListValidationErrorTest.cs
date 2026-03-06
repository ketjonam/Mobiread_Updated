using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Readers.ReaderListTests
{
    [TestFixture]
    public class ReaderListValidationErrorTest : BasePage
    {
        [Test]
        public void ReaderListValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Readers List module validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Readers List module.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Readers List module");
        }
    }
}
