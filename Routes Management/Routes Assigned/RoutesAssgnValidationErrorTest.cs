using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.RoutesAssignedTests
{
    [TestFixture]
    public class RoutesAssgnValidationErrorTest : BasePage
    {
        [Test]
        public void RoutesAssgnValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Routes Assigned module validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Routes Assigned module.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Routes Assigned module");
        }
    }
}
