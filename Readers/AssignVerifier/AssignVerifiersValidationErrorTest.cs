using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;

namespace Mobiread.Readers.AssignVerifierTests
{
    [TestFixture]
    public class AssignVerifiersValidationErrorTest : BasePage
    {
        [Test]
        public void AssignVerifiersValidationError_Should_Show_Validation_Error_When_Required_Fields_Are_Empty()
        {
            TestLogger.Step("Assign Verifiers module validation error test started.");

            var login = new LoginPage(driver);
            login.SubmitEmptyLogin();

            TestLogger.Step("Validating required-field/validation error for Assign Verifiers module.");
            ValidationErrorAssert.AssertEmptyLoginShowsValidationError(driver, "Assign Verifiers module");
        }
    }
}
