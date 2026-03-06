using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Devices.AppVersionTests
{
    [TestFixture]
    public class AppVersionValidationErrorTest : BasePage
    {
        [Test]
        public void AppVersionValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("App Version module validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for App Version module.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "App Version module");
        }
    }
}
