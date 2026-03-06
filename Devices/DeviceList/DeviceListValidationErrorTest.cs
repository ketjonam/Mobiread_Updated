using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Devices.DeviceListTests
{
    [TestFixture]
    public class DeviceListValidationErrorTest : BasePage
    {
        [Test]
        public void DeviceListValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Device List module validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Device List module.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Device List module");
        }
    }
}
