using System;
using System.IO;
using JacqGame.Health;
using JacqGame.Levels;
using JacqGame.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Object = UnityEngine.Object;

namespace JacqGame.EditorTools
{
    // Editor-only visual checks. Uses real input and the existing contact enemy,
    // with no direct sprite/Animator changes, teleports or damage overrides.
    [InitializeOnLoad]
    public static class PlayerPoseWalkthrough
    {
        private const string Active = "JacqGame.PlayerPoseWalkthrough";
        private const string Log = "Logs/PlayerPoseWalkthrough.txt";
        private static readonly string[] Expected = { "Idle", "Walk", "Run", "Jump", "Idle", "Walk", "Hurt", "Idle" };
        private static Keyboard keyboard;
        private static LevelFlowController flow;
        private static PlayerController2D motor;
        private static PlayerLifeController life;
        private static SpriteRenderer visual;
        private static Rigidbody2D body;
        private static Animator animator;
        private static int stage;
        private static float phaseStart = -1;
        private static bool started;

        static PlayerPoseWalkthrough()
        {
            EditorApplication.update += Update;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredEditMode) return;
                Release(); started = false; stage = 0; phaseStart = -1;
            };
        }

        [MenuItem("JacqGame/Sandbox/Validate Player Poses in Game")]
        public static void Start()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(SandboxSceneBuilder.ScenePath);
            Directory.CreateDirectory("Logs");
            File.WriteAllText(Log, "Real input/contact validation; pause stops for Game view inspection.\n");
            UnityEditor.SessionState.SetBool(Active, true);
            EditorApplication.isPlaying = true;
        }

        private static void Update()
        {
            if (!UnityEditor.SessionState.GetBool(Active, false) || !EditorApplication.isPlaying || EditorApplication.isPaused) return;
            try { Step(); }
            catch (Exception error)
            {
                File.AppendAllText(Log, "FAILED: " + error.Message + "\n");
                Debug.LogException(error); Release(); EditorApplication.isPaused = true;
            }
        }

        private static void Step()
        {
            // Toolbar inspection can move focus away from Game and reset input.
            // Focus the real Game view before beginning the next input phase.
            if (EditorWindow.focusedWindow == null || EditorWindow.focusedWindow.GetType().Name != "GameView")
            {
                EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();
                phaseStart = -1;
                return;
            }
            if (flow == null) flow = Object.FindAnyObjectByType<LevelFlowController>();
            if (flow == null || flow.Session == null || flow.IsLoading) return;
            if (!started) { started = true; flow.StartGame(); flow = null; return; }
            if (keyboard == null)
            {
                motor = Object.FindAnyObjectByType<PlayerController2D>();
                if (motor == null) return;
                body = motor.GetComponent<Rigidbody2D>(); life = motor.GetComponent<PlayerLifeController>();
                animator = motor.GetComponent<Animator>(); visual = motor.GetComponentInChildren<SpriteRenderer>();
                keyboard = InputSystem.AddDevice<Keyboard>("Player pose inspection keyboard");
            }
            if (phaseStart < 0) phaseStart = Time.time;
            Key[] keys = stage == 1 ? new[] { Key.D } : stage == 2 ? new[] { Key.D, Key.LeftShift } :
                stage == 3 && Time.time - phaseStart < 0.08f ? new[] { Key.Space } :
                stage == 5 || stage == 6 ? new[] { Key.A } : Array.Empty<Key>();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            float elapsed = Time.time - phaseStart;
            if (elapsed > 12) throw new InvalidOperationException("Stage timed out: " + stage);
            float duration = stage == 2 ? 0.12f : stage == 3 ? 0.16f : stage == 4 ? 1.1f : stage == 7 ? 1.65f : 0.25f;
            if (elapsed < duration) return;
            if (stage == 6 && (!life.IsInvulnerable || visual.sprite.name != "Jacq_Hurt" || visual.color.a > 0.5f)) return;
            if (visual.sprite.name != "Jacq_" + Expected[stage] || !animator.GetCurrentAnimatorStateInfo(0).IsName(Expected[stage]))
            {
                if (elapsed < 0.8f) return;
                throw new InvalidOperationException($"Stage {stage}: expected {Expected[stage]}, got {visual.sprite.name}; " +
                    $"velocity={body.linearVelocity}; speed={animator.GetFloat("Speed")}; running={animator.GetBool("Running")}; " +
                    $"grounded={animator.GetBool("Grounded")}; hurt={animator.GetBool("Hurt")}; " +
                    $"state={animator.GetCurrentAnimatorStateInfo(0).shortNameHash}; RunHash={Animator.StringToHash("Run")}.");
            }
            if (stage == 1 && Mathf.Abs(body.linearVelocity.x - 5) > 0.1f ||
                stage == 2 && Mathf.Abs(body.linearVelocity.x - 8) > 0.1f ||
                stage == 5 && !visual.flipX || stage == 7 && life.IsInvulnerable)
                throw new InvalidOperationException("Movement/facing/recovery assertion failed at stage " + stage);
            string result = $"PASS {stage} {Expected[stage]}: position={body.position}, velocity={body.linearVelocity}, " +
                $"flipX={visual.flipX}, alpha={visual.color.a:F2}, lives={flow.Session.Lives}, " +
                $"invulnerable={life.IsInvulnerable}, camera={Camera.main.orthographicSize}, " +
                $"pixels={Camera.main.pixelWidth}x{Camera.main.pixelHeight}.\n";
            File.AppendAllText(Log, result); Debug.Log(result);
            stage++; phaseStart = -1;
            if (stage == Expected.Length) { File.AppendAllText(Log, "COMPLETE: all eight checks passed.\n"); Release(); }
            EditorApplication.isPaused = true;
        }

        private static void Release()
        {
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            keyboard = null; UnityEditor.SessionState.SetBool(Active, false);
        }
    }
}
