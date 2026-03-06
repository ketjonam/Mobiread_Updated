using OpenQA.Selenium;
using Mobiread.Test.Utilities;

namespace Mobiread.Test.Login
{
    class LoginPage : BasePage
    {
        public IWebElement Fusha_Perdoruesi => driver.FindElement(By.Name("username"));
        public IWebElement Fusha_Fjalekalimi => driver.FindElement(By.Name("password"));
        public IWebElement CheckBox_MeMbajMend => driver.FindElement(By.XPath("/html/body/div/div/div/form/div[3]/label/span[1]/input"));
        public IWebElement Butoni_Hyr => driver.FindElement(By.XPath("/html/body/div/div/div/form/button"));

        public LoginPage(IWebDriver driver) : base(driver) { }

        public void PerformLogin()
        {
            // Existing behavior kept as-is (default credentials).
            PerformLogin("ketjona.test1", "Ketjona12@!", rememberMe: true);
        }

        public void PerformLogin(string username, string password, bool rememberMe = false)
        {
            TestLogger.Step("Navigating to Login page.");
            driver.Url = TestConfig.LoginUrl;

            TestLogger.Step("Typing username.");
            Fusha_Perdoruesi.Clear();
            Fusha_Perdoruesi.SendKeys(username);

            TestLogger.Step("Typing password.");
            Fusha_Fjalekalimi.Clear();
            Fusha_Fjalekalimi.SendKeys(password);

            if (rememberMe)
            {
                TestLogger.Step("Clicking Remember me checkbox.");
                CheckBox_MeMbajMend.Click();
            }

            TestLogger.Step("Clicking Login button.");
            Butoni_Hyr.Click();
        }

        public void SubmitEmptyLogin()
        {
            TestLogger.Step("Navigating to Login page.");
            driver.Url = TestConfig.LoginUrl;

            TestLogger.Step("Submitting empty Login form.");
            Butoni_Hyr.Click();
        }
    }
}
