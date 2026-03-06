using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Test.Login
{
    [TestFixture]
    public class LoginValidationErrorTest : BasePage
    {
        [Test]
        public void LoginValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Login flow validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Login flow.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Login flow");
        }
    }
}
