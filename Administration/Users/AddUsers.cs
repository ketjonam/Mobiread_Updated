using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using Mobiread.Test.Utilities;

namespace Mobiread.Test.AddUsers
{
    public class AddUsersPage : BasePage
    {
        private readonly WebDriverWait wait;

        private readonly By addButton =
            By.CssSelector("button[aria-label='Add new user']");

        private readonly By nameInput =
            By.Name("name");

        private readonly By surnameInput =
            By.Name("surname");

        private readonly By emailInput =
            By.Name("email");

        private readonly By passwordInput =
            By.Name("password");

        private readonly By roleOpenButton =
            By.XPath("//legend[.//span[normalize-space()='Roles']]/ancestor::div[contains(@class,'MuiOutlinedInput-root')]//button[@aria-label='Open']");

        private By roleOption(string roleName) =>
            By.XPath($"//li[@role='option' and normalize-space()='{roleName}']");

        private readonly By confirmAddButton =
            By.XPath("//div[contains(@class,'MuiDialogActions-root')]//button[2]");

       

        public AddUsersPage(IWebDriver driver) : base(driver)
        {
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(12));
        }

        public void AddNewUsers()
        {
            TestLogger.Step("Waiting for Add New User button.");
            wait.Until(ExpectedConditions.ElementToBeClickable(addButton)).Click();

            TestLogger.Step("Entering Name for new user.");
            wait.Until(ExpectedConditions.ElementIsVisible(nameInput)).SendKeys("Ketjona");
            TestLogger.Step("Entering Surname for new user.");
            driver.FindElement(surnameInput).SendKeys("Mema");
            TestLogger.Step("Entering Email for new user.");
            driver.FindElement(emailInput).SendKeys("ketjona.mema@kreatx.com");
            TestLogger.Step("Entering Password for new user.");
            driver.FindElement(passwordInput).SendKeys("Ketjona12@!");

            TestLogger.Step("Selecting Admin role for new user.");
            SelectRole("Admin");

            TestLogger.Step("Confirming Add New User action.");
            wait.Until(ExpectedConditions.ElementToBeClickable(confirmAddButton)).Click();
        }

        private void SelectRole(string roleName)
        {
            TestLogger.Step($"Opening Roles dropdown to select: {roleName}.");
            wait.Until(ExpectedConditions.ElementToBeClickable(roleOpenButton)).Click();

            TestLogger.Step($"Selecting role option: {roleName}.");
            wait.Until(ExpectedConditions.ElementToBeClickable(roleOption(roleName))).Click();
        }
    }
}