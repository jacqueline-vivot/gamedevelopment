using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace JacqGame.EditorTools
{
    public static class SandboxTestRunner
    {
        private static TestRunnerApi api;

        [MenuItem("JacqGame/Sandbox/Run Movement Tests")]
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
