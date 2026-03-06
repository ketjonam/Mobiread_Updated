using System;
using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Mobiread.Test.Utilities
{
    public static class ValidationErrorAssert
    {
        public static void AssertEmptyLoginShowsValidationError(IWebDriver driver, string flowName)
        {
            Assert.That(IsAnyValidationErrorVisible(driver), Is.True,
                $"Expected a validation error message for {flowName} after submitting empty required fields.");
        }

        public static bool IsAnyValidationErrorVisible(IWebDriver driver, int timeoutSeconds = 8)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));

            try
            {
                return wait.Until(d =>
                {
                    var candidates = new[]
                    {
                        By.CssSelector("[role='alert']"),
                        By.CssSelector(".MuiAlert-message"),
                        By.CssSelector(".MuiFormHelperText-root"),
                        By.CssSelector(".Mui-error"),
                        By.CssSelector(".error"),
                        By.CssSelector(".text-danger"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'required')]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'mandatory')]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'please fill')]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'invalid')]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'gabim')]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'error')]"),
                    };

                    foreach (var by in candidates)
                    {
                        var elements = d.FindElements(by);
                        if (elements.Any(e => e.Displayed && (!string.IsNullOrWhiteSpace(e.Text) || !string.IsNullOrWhiteSpace(e.GetAttribute("innerText")))))
                            return true;
                    }

                    return false;
                });
            }
            catch
            {
                return false;
            }
        }
    }
}
