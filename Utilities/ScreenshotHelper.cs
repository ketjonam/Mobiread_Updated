
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.IO;

namespace Mobiread.Test.Utilities
{
    public static class ScreenshotHelper
    {
        public static string? Capture(IWebDriver driver, string reason)
        {
            try
            {
                if (driver is not ITakesScreenshot takesScreenshot)
                    return null;

                TestLogger.EnsureFolders();

                var safeTestName = MakeFileSafe(TestContext.CurrentContext.Test.FullName);
                var ts = DateTime.Now.ToString("yyyyMMdd_HHmmssfff");
                var fileName = $"{safeTestName}_{MakeFileSafe(reason)}_{ts}.png";
                var fullPath = Path.Combine(TestLogger.ScreenshotsRoot, fileName);

                var screenshot = takesScreenshot.GetScreenshot();
                screenshot.SaveAsFile(fullPath);

                // Attach so it's visible in many runners
                TestContext.AddTestAttachment(fullPath, $"Screenshot: {reason}");

                return fullPath;
            }
            catch
            {
                return null;
            }
        }

        private static string MakeFileSafe(string name)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name.Length > 160 ? name.Substring(0, 160) : name;
        }
    }
}
