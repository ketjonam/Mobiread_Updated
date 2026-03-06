using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Administration.Users
{
    [TestFixture]
    public class AdministrationValidationErrorTest : BasePage
    {
        [Test]
        public void AdministrationValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Administrator flow validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Administrator flow.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Administrator flow");
        }
    }
}
