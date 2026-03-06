using System;
using System.Linq;
using Mobiread.Test;
using Mobiread.Test.Login;
using Mobiread.Test.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Mobiread.Administration.Users
{
    [TestFixture]
    public class AdministrationServerErrorTest : BasePage
    {
        [Test]
        public void Administrator_Login_Should_Show_Server_Error_When_Credentials_Are_Invalid()
        {
            TestLogger.Step("Administrator server error test started.");

            var login = new LoginPage(driver);
            login.PerformLogin("invalid.admin", "wrong-password", rememberMe: false);

            TestLogger.Step("Validating that authentication/server error is visible for Administrator flow.");
            Assert.That(IsAnyAuthErrorVisible(driver), Is.True,
                "Expected an authentication/server error message for invalid Administrator credentials.");
        }

        private static bool IsAnyAuthErrorVisible(IWebDriver driver)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            try
            {
                return wait.Until(d =>
                {
                    var candidates = new[]
                    {
                        By.CssSelector("[role='alert']"),
                        By.CssSelector(".MuiAlert-message"),
                        By.CssSelector(".MuiSnackbar-root"),
                        By.CssSelector(".error"),
                        By.CssSelector(".text-danger"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'invalid') ]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'unauthorized') ]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'forbidden') ]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'credentials') ]"),
                        By.XPath("//*[contains(translate(normalize-space(.), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'gabim') ]"),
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
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        [TestCase(500, "Internal Server Error")]
        [TestCase(503, "Service Unavailable")]
        [TestCase(504, "Gateway Timeout")]
        [TestCase(408, "Request Timeout")]
        public void AdministrationServerErrorTest_Should_Show_HTTP_Server_Error_Page(int statusCode, string statusLabel)
        {
            TestLogger.Step("Simulating HTTP " + statusCode + " - " + statusLabel + " for Administrator flow.");
            ServerErrorScenarioAssert.AssertKnownServerErrorStatus(driver, statusCode, "Administrator flow");
        }

    }
}
