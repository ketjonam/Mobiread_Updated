using Mobiread.Test.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace Mobiread.Test.Login
{
    [TestFixture]
    public class LoginServerErrorTest : BasePage
    {
        [Test]
        public void Login_Should_Show_Server_Error_When_Credentials_Are_Invalid()
        {
            TestLogger.Step("Arrange: attempt login with invalid credentials.");
            var page = new LoginPage(driver);
            page.PerformLogin("invalid.user", "wrong-password", rememberMe: false);

            TestLogger.Step("Assert: server/auth error is displayed.");
            Assert.That(IsAnyAuthErrorVisible(driver), Is.True, "Expected an authentication/server error message after invalid credentials.");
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
                        By.XPath("//*[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'invalid')]"),
                        By.XPath("//*[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'unauthorized')]"),
                        By.XPath("//*[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'forbidden')]"),
                        By.XPath("//*[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'credentials')]"),
                        By.XPath("//*[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'gabim')]"),
                        By.XPath("//*[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'fjalëkalim') or contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'fjalekalim')]"),
                    };

                    foreach (var by in candidates)
                    {
                        var els = d.FindElements(by);
                        if (els != null && els.Any(e => e.Displayed && (!string.IsNullOrWhiteSpace(e.Text) || e.GetAttribute("innerText")?.Length > 0)))
                            return true;
                    }

                    // Sometimes the error shows as a query param / state change; at least detect staying on /login
                    var url = d.Url ?? "";
                    if (url.Contains("/login", StringComparison.OrdinalIgnoreCase))
                    {
                        // still on login, likely failed; but require some message if possible
                    }

                    return false;
                });
            }
            catch
            {
                return false;
            }
        }

        [TestCase(500, "Internal Server Error")]
        [TestCase(503, "Service Unavailable")]
        [TestCase(504, "Gateway Timeout")]
        [TestCase(408, "Request Timeout")]
        public void LoginServerErrorTest_Should_Show_HTTP_Server_Error_Page(int statusCode, string statusLabel)
        {
            TestLogger.Step("Simulating HTTP " + statusCode + " - " + statusLabel + " for Login module.");
            ServerErrorScenarioAssert.AssertKnownServerErrorStatus(driver, statusCode, "Login module");
        }

    }
}
