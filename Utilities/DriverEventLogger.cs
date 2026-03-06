using OpenQA.Selenium;
using OpenQA.Selenium.Support.Events;
using System;

namespace Mobiread.Test.Utilities
{
    /// <summary>
    /// Subscribes to EventFiringWebDriver events and writes them to TestLogger.
    /// This gives step-by-step logging across ALL tests without changing test code.
    /// </summary>
    public static class DriverEventLogger
    {
        public static void Attach(EventFiringWebDriver driver)
        {
            if (driver == null) return;

            driver.Navigating += OnNavigating;
            driver.Navigated += OnNavigated;
            driver.ElementClicking += OnElementClicking;
            driver.ElementClicked += OnElementClicked;
            driver.ElementValueChanging += OnElementValueChanging;
            driver.ElementValueChanged += OnElementValueChanged;
            driver.ExceptionThrown += OnExceptionThrown;
        }

        public static void Detach(EventFiringWebDriver driver)
        {
            if (driver == null) return;

            driver.Navigating -= OnNavigating;
            driver.Navigated -= OnNavigated;
            driver.ElementClicking -= OnElementClicking;
            driver.ElementClicked -= OnElementClicked;
            driver.ElementValueChanging -= OnElementValueChanging;
            driver.ElementValueChanged -= OnElementValueChanged;
            driver.ExceptionThrown -= OnExceptionThrown;
        }

        private static void OnNavigating(object? sender, WebDriverNavigationEventArgs e)
        {
            try { TestLogger.Step($"NAVIGATE -> {e?.Url}"); } catch { }
        }

        private static void OnNavigated(object? sender, WebDriverNavigationEventArgs e)
        {
            try { TestLogger.Step($"NAVIGATED <- {e?.Url}"); } catch { }
        }

        private static void OnElementClicking(object? sender, WebElementEventArgs e)
        {
            try { TestLogger.Step($"CLICK -> {DescribeElement(e?.Element)}"); } catch { }
        }

        private static void OnElementClicked(object? sender, WebElementEventArgs e)
        {
            try { TestLogger.Step($"CLICKED <- {DescribeElement(e?.Element)}"); } catch { }
        }

        private static void OnElementValueChanging(object? sender, WebElementValueEventArgs e)
        {
            try
            {
                var val = e?.Value;
                if (val != null && val.Length > 150) val = val.Substring(0, 150) + "...";
                TestLogger.Step($"TYPE -> {DescribeElement(e?.Element)} = \"{val}\"");
            }
            catch { }
        }

        private static void OnElementValueChanged(object? sender, WebElementValueEventArgs e)
        {
            try { TestLogger.Step($"TYPED <- {DescribeElement(e?.Element)}"); } catch { }
        }

        private static void OnExceptionThrown(object? sender, WebDriverExceptionEventArgs e)
        {
            try
            {
                if (e?.ThrownException != null)
                    TestLogger.Error($"WEBDRIVER EXCEPTION: {e.ThrownException.GetType().Name} - {e.ThrownException.Message}");
            }
            catch { }
        }

        private static string DescribeElement(IWebElement? el)
        {
            if (el == null) return "(null element)";
            try
            {
                var tag = Safe(() => el.TagName) ?? "?";
                var id = Safe(() => el.GetAttribute("id"));
                var name = Safe(() => el.GetAttribute("name"));
                var aria = Safe(() => el.GetAttribute("aria-label"));
                var cls = Safe(() => el.GetAttribute("class"));

                string pick(string? s) => string.IsNullOrWhiteSpace(s) ? "" : s.Trim();

                var parts = "";
                if (!string.IsNullOrWhiteSpace(id)) parts += $"#{pick(id)}";
                if (string.IsNullOrWhiteSpace(parts) && !string.IsNullOrWhiteSpace(name)) parts += $"[name='{pick(name)}']";
                if (!string.IsNullOrWhiteSpace(aria)) parts += $"[aria-label='{pick(aria)}']";
                if (!string.IsNullOrWhiteSpace(cls)) parts += $".{pick(cls).Replace(" ", ".")}";

                return $"{tag}{parts}";
            }
            catch
            {
                return "(element)";
            }
        }

        private static string? Safe(Func<string> getter)
        {
            try { return getter(); } catch { return null; }
        }
    }
}
