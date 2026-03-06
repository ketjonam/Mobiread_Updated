using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.RoutesManagement.RoutesTests
{
    [TestFixture]
    public class RoutesValidationErrorTest : BasePage
    {
        [Test]
        public void RoutesValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Routes module validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Routes module.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Routes module");
        }
    }
}
