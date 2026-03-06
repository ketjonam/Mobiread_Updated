using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Test.RolesTest
{
    [TestFixture]
    public class RolesValidationErrorTest : BasePage
    {
        [Test]
        public void RolesValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Roles module validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Roles module.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Roles module");
        }
    }
}
