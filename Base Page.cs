using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.Events;
using Mobiread.Test.Utilities;
using System;

namespace Mobiread.Test
{
    public abstract class BasePage
    {
        protected IWebDriver driver;
        private EventFiringWebDriver? eventDriver;

        protected BasePage(IWebDriver driver)
        {
            this.driver = driver;
        }

        protected BasePage()
        {
            var options = new EdgeOptions();
            options.AddArgument("start-maximized");

            // Wrap the real driver with EventFiringWebDriver so we can log steps for ALL tests automatically
            eventDriver = new EventFiringWebDriver(new EdgeDriver(options));
            driver = eventDriver;
        }

        [SetUp]
        public void _BaseSetup()
        {
            TestLogger.EnsureFolders();
            TestLogger.StartTest();

            try
            {
                if (eventDriver != null)
                    DriverEventLogger.Attach(eventDriver);
            }
            catch { }

            try
            {
                if (driver != null)
                {
                    TestLogger.Info($"Browser: {driver.GetType().Name}");
                    TestLogger.Info($"Initial URL: {SafeGetUrl()}");
                }
            }
            catch
            {
                // ignore
            }
        }

        [TearDown]
        public void _BaseTearDown()
        {
            try
            {
                var outcome = TestContext.CurrentContext.Result.Outcome.Status.ToString();
                var message = TestContext.CurrentContext.Result.Message;

                if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
                {
                    TestLogger.Error("Test failed.");
                    if (!string.IsNullOrWhiteSpace(message))
                        TestLogger.Error(message!);

                    var path = ScreenshotHelper.Capture(driver, "FAILED");
                    if (!string.IsNullOrWhiteSpace(path))
                        TestLogger.Info($"Screenshot saved: {path}");

                    TestLogger.Info($"URL at failure: {SafeGetUrl()}");
                }

                try
                {
                    if (eventDriver != null)
                        DriverEventLogger.Detach(eventDriver);
                }
                catch { }

                TestLogger.EndTest(outcome, !string.IsNullOrWhiteSpace(message) ? $"Message: {message}" : null);
            }
            catch
            {
                // ignore
            }
            finally
            {
                try
                {
                    driver?.Quit();
                }
                catch { }

                try
                {
                    (driver as IDisposable)?.Dispose();
                }
                catch { }

                try
                {
                    eventDriver?.Dispose();
                }
                catch { }
            }
        }

        public void CloseBrowser()
        {
            try
            {
                TestLogger.Step("Closing browser.");
            }
            catch { }

            driver.Quit();
        }

        private string SafeGetUrl()
        {
            try { return driver?.Url ?? "(null)"; }
            catch { return "(unavailable)"; }
        }
    }
}
