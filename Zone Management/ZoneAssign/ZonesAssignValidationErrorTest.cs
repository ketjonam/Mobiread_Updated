using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Test.ZoneAssign
{
    [TestFixture]
    public class ZonesAssignValidationErrorTest : BasePage
    {
        [Test]
        public void ZonesAssignValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Zone Assign module validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Zone Assign module.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Zone Assign module");
        }
    }
}
