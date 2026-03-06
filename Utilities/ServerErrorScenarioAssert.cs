using System;
using System.Collections.Generic;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Mobiread.Test.Utilities
{
    public static class ServerErrorScenarioAssert
    {
        private static readonly Dictionary<int, string> ExpectedPhrases = new()
        {
            [500] = "Internal Server Error",
            [503] = "Service Unavailable",
            [504] = "Gateway Timeout",
            [408] = "Request Timeout"
        };

        public static void AssertKnownServerErrorStatus(IWebDriver driver, int statusCode, string flowName)
        {
            if (!ExpectedPhrases.TryGetValue(statusCode, out var expectedPhrase))
                throw new ArgumentOutOfRangeException(nameof(statusCode), $"Unsupported status code: {statusCode}");

            var url = BuildSimulationUrl(statusCode);

            TestLogger.Step($"[{flowName}] Open server-error simulation URL: {url}");
            driver.Navigate().GoToUrl(url);

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
            bool pageLoaded = wait.Until(d =>
            {
                var source = SafeRead(() => d.PageSource);
                var title = SafeRead(() => d.Title);
                var body = SafeRead(() => d.FindElement(By.TagName("body")).Text);

                return ContainsToken(source, statusCode, expectedPhrase)
                    || ContainsToken(title, statusCode, expectedPhrase)
                    || ContainsToken(body, statusCode, expectedPhrase);
            });

            var pageTitle = SafeRead(() => driver.Title);
            var pageBody = SafeRead(() => driver.FindElement(By.TagName("body")).Text);

            TestLogger.Info($"[{flowName}] Landed URL: {SafeRead(() => driver.Url)}");
            TestLogger.Info($"[{flowName}] Page title: {pageTitle}");
            TestLogger.Info($"[{flowName}] Page body preview: {Trim(pageBody, 180)}");

            Assert.That(pageLoaded, Is.True,
                $"Expected simulated HTTP {statusCode} ({expectedPhrase}) page to be visible for {flowName}.");
        }

        private static string BuildSimulationUrl(int statusCode)
        {
            return statusCode switch
            {
                408 => "https://httpstat.us/408?sleep=5000",
                504 => "https://httpstat.us/504?sleep=5000",
                _ => $"https://httpstat.us/{statusCode}"
            };
        }

        private static bool ContainsToken(string? text, int statusCode, string expectedPhrase)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            return text.Contains(statusCode.ToString(), StringComparison.OrdinalIgnoreCase)
                || text.Contains(expectedPhrase, StringComparison.OrdinalIgnoreCase);
        }

        private static string SafeRead(Func<string> getter)
        {
            try { return getter() ?? string.Empty; }
            catch { return string.Empty; }
        }

        private static string Trim(string? value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            value = value.Replace(Environment.NewLine, " ").Trim();
            return value.Length <= maxLength ? value : value.Substring(0, maxLength) + "...";
        }
    }
}
