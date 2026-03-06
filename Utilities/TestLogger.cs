
using NUnit.Framework;
using System;
using System.Globalization;
using System.IO;

namespace Mobiread.Test.Utilities
{
    public static class TestLogger
    {
        private static readonly object _lock = new object();

        public static string ArtifactsRoot => ProjectPaths.TestArtifactsRoot;

        public static string LogsRoot => ProjectPaths.LogsRoot;

        public static string ScreenshotsRoot => ProjectPaths.ScreenshotsRoot;

        public static string CurrentTestLogPath
        {
            get
            {
                var safeName = MakeFileSafe($"{TestContext.CurrentContext.Test.FullName}");
                return Path.Combine(LogsRoot, $"{safeName}.log");
            }
        }

        public static void EnsureFolders()
        {
            Directory.CreateDirectory(ArtifactsRoot);
            Directory.CreateDirectory(LogsRoot);
            Directory.CreateDirectory(ScreenshotsRoot);
        }

        public static void StartTest()
        {
            EnsureFolders();
            WriteLine("=== TEST START ===");
            WriteLine($"Test: {TestContext.CurrentContext.Test.FullName}");
            WriteLine($"Start: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
        }

        public static void EndTest(string status, string? extra = null)
        {
            WriteLine($"Status: {status}");
            if (!string.IsNullOrWhiteSpace(extra))
                WriteLine(extra!);
            WriteLine($"End: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
            WriteLine("=== TEST END ===");
        }

        public static void Step(string message)
        {
            WriteLine($"STEP: {message}");
        }

        public static void Info(string message) => WriteLine($"INFO: {message}");

        public static void Warn(string message) => WriteLine($"WARN: {message}");

        public static void Error(string message) => WriteLine($"ERROR: {message}");

        private static void WriteLine(string line)
        {
            var stamp = DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
            var full = $"[{stamp}] {line}";

            // NUnit output (visible in test runner)
            TestContext.Progress.WriteLine(full);

            // File output
            lock (_lock)
            {
                EnsureFolders();
                File.AppendAllText(CurrentTestLogPath, full + Environment.NewLine);
            }
        }

        private static string MakeFileSafe(string name)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            // Keep it reasonably short for Windows paths
            return name.Length > 160 ? name.Substring(0, 160) : name;
        }
    }
}
