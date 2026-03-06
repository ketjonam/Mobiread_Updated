using System;
using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Mobiread.Test.Utilities
{
    public static class AuthenticationErrorAssert
    {
        public static void AssertInvalidCredentialsShowError(IWebDriver driver, string flowName)
        {
            Assert.That(IsAnyAuthErrorVisible(driver), Is.True,
                $"Expected an authentication/server error message for {flowName} after invalid credentials.");
        }

        public static bool IsAnyAuthErrorVisible(IWebDriver driver, int timeoutSeconds = 10)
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
                        By.CssSelector(".MuiSnackbar-root"),
                        By.CssSelector(".MuiFormHelperText-root"),
                        By.CssSelector(".Mui-error"),
                        By.CssSelector(".error"),
                        By.CssSelector(".text-danger"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'invalid')]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'unauthorized')]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'forbidden')]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'credentials')]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'gabim')]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'error')]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'fjalëkalim') or contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'fjalekalim')]"),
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
