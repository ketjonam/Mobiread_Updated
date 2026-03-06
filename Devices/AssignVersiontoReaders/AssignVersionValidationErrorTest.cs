using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Devices.AssignVersion
{
    [TestFixture]
    public class AssignVersionValidationErrorTest : BasePage
    {
        [Test]
        public void AssignVersionValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Assign Version module validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Assign Version module.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Assign Version module");
        }
    }
}
