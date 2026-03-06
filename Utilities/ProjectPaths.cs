using System;
using System.IO;

namespace Mobiread.Test.Utilities
{
    public static class ProjectPaths
    {
        private static string? _projectRoot;

        public static string ProjectRoot
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_projectRoot))
                    return _projectRoot!;

                var dir = new DirectoryInfo(AppContext.BaseDirectory);
                while (dir != null)
                {
                    if (File.Exists(Path.Combine(dir.FullName, "Mobiread.sln")) ||
                        File.Exists(Path.Combine(dir.FullName, "Mobiread.csproj")))
                    {
                        _projectRoot = dir.FullName;
                        return _projectRoot;
                    }
                    dir = dir.Parent;
                }

                _projectRoot = AppContext.BaseDirectory;
                return _projectRoot;
            }
        }

        public static string TestArtifactsRoot => Path.Combine(ProjectRoot, "TestArtifacts");
        public static string LogsRoot => Path.Combine(TestArtifactsRoot, "Logs");
        public static string ScreenshotsRoot => Path.Combine(TestArtifactsRoot, "Screenshots");
    }
}
