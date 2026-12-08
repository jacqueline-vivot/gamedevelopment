using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace JacqGame.EditorTools
{
    public static class SandboxTestRunner
    {
        private static TestRunnerApi api;

        [MenuItem("JacqGame/Sandbox/Build Windows Smoke Test")]
        public static void BuildWindows()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            SandboxSceneBuilder.Generate();
            Directory.CreateDirectory("Builds/Sandbox");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { SandboxSceneBuilder.ScenePath },
                locationPathName = "Builds/Sandbox/JacqGame.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            });
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/SandboxBuildResult.txt",
                $"{report.summary.result}; errors={report.summary.totalErrors}; warnings={report.summary.totalWarnings}");
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.InvalidOperationException("Sandbox Windows build failed; see Console and Logs/SandboxBuildResult.txt.");
            Debug.Log("Sandbox Windows build succeeded: Builds/Sandbox/JacqGame.exe");
        }

        [MenuItem("JacqGame/Sandbox/Run All Play Mode Tests")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            api = ScriptableObject.CreateInstance<TestRunnerApi>();
            api.RegisterCallbacks(new Results());
            api.Execute(new ExecutionSettings(new Filter
            {
                testMode = TestMode.PlayMode,
                assemblyNames = new[] { "JacqGame.PlayModeTests" }
            }));
        }

        private sealed class Results : ICallbacks
        {
            public void RunStarted(ITestAdaptor testsToRun) { }
            public void TestStarted(ITestAdaptor test) { }
            public void TestFinished(ITestResultAdaptor result) { }

            public void RunFinished(ITestResultAdaptor result)
            {
                Directory.CreateDirectory("Logs");
                TestRunnerApi.SaveResultToFile(result, "Logs/SandboxPlayModeResults.xml");
                Debug.Log($"Sandbox Play Mode: {result.PassCount} passed; {result.FailCount} failed. " +
                    "Results: Logs/SandboxPlayModeResults.xml");
            }
        }
    }
}
