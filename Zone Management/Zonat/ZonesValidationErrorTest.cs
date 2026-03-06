using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Test.Zonat
{
    [TestFixture]
    public class ZonesValidationErrorTest : BasePage
    {
        [Test]
        public void ZonesValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Zones module validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Zones module.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Zones module");
        }
    }
}
