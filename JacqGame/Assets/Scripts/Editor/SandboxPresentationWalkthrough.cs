using System;
using System.IO;
using JacqGame.Core;
using JacqGame.Health;
using JacqGame.Levels;
using JacqGame.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using EditorSession = UnityEditor.SessionState;
using GameState = JacqGame.Core.SessionState;

namespace JacqGame.EditorTools
{
    // Editor-only inspection route. Drives the real input/physics and stops in Game
    // at the left edge, checkpoint, middle and end. No teleports or gameplay overrides.
    [InitializeOnLoad]
    public static class SandboxPresentationWalkthrough
    {
        private const string ActiveKey = "JacqGame.PresentationWalk.Active";
        private const string LogPath = "Logs/SandboxPresentationWalkthrough.txt";
        private static readonly float[] Stops = { -8.15f, 7.5f, 18.8f, 31.4f, 33.2f };
        private static Keyboard keyboard;
        private static PlayerController2D player;
        private static Rigidbody2D body;
        private static LevelFlowController flow;
        private static Collider2D[] terrain;
        private static EnemyContact2D[] enemies;
        private static SpriteRenderer background;
        private static int stop;
        private static bool startedGame, bound, settling, inspectStop;
        private static double beginTime;
        private static float settleUntil, jumpUntil, nextJumpAt;

        static SandboxPresentationWalkthrough()
        {
            EditorApplication.update += Update;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredEditMode) Cleanup();
            };
        }

        [MenuItem("JacqGame/Sandbox/Start Presentation Walkthrough")]
        public static void Start()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SandboxBackgroundBuilder.Apply();
            Directory.CreateDirectory("Logs");
            File.WriteAllText(LogPath, $"Presentation route: village scale 2.1, camera {SandboxBackgroundBuilder.CameraSize}; " +
                "real keyboard input, no teleports or life overrides.\n");
            EditorSession.SetBool(ActiveKey, true);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("JacqGame/Sandbox/Continue Presentation Walkthrough")]
        public static void Continue()
        {
            if (!EditorSession.GetBool(ActiveKey, false) || !inspectStop) return;
            inspectStop = false;
            EditorApplication.isPaused = false;
        }

        private static void Update()
        {
            if (!EditorSession.GetBool(ActiveKey, false) || !EditorApplication.isPlaying || EditorApplication.isPaused) return;
            try { Walk(); }
            catch (Exception error)
            {
                File.AppendAllText(LogPath, "FAILED: " + error.Message + "\n");
                Debug.LogException(error);
                ReleaseInput();
                EditorSession.SetBool(ActiveKey, false);
                EditorApplication.isPaused = true;
            }
        }

        private static void Walk()
        {
            if (beginTime == 0) beginTime = EditorApplication.timeSinceStartup;
            if (EditorApplication.timeSinceStartup - beginTime > 600) throw new InvalidOperationException("Presentation route timed out.");
            if (flow == null) flow = UnityEngine.Object.FindAnyObjectByType<LevelFlowController>();
            if (flow == null || flow.Session == null) return;
            if (!startedGame)
            {
                startedGame = true;
                flow.StartGame();
                flow = null;
                return;
            }
            if (flow.IsLoading) return;
            if (!bound)
            {
                player = UnityEngine.Object.FindAnyObjectByType<PlayerController2D>();
                if (player == null) return;
                body = player.GetComponent<Rigidbody2D>();
                background = GameObject.Find("Background_Village").GetComponent<SpriteRenderer>();
                terrain = UnityEngine.Object.FindObjectsByType<Collider2D>();
                enemies = UnityEngine.Object.FindObjectsByType<EnemyContact2D>();
                keyboard = InputSystem.AddDevice<Keyboard>("Sandbox presentation validation keyboard");
                bound = true;
                Record("START");
            }
            VerifyViewport();
            if (flow.Session.State == GameState.GameOver)
                throw new InvalidOperationException("Game Over during the route; inspect actual hazards and retry.");
            if (flow.Session.State == GameState.Victory)
            {
                Record("VICTORY: traversed left edge to exit using real controls");
                ReleaseInput();
                EditorSession.SetBool(ActiveKey, false);
                EditorApplication.isPaused = true;
                return;
            }
            if (settling)
            {
                SetKeys();
                if (Time.time < settleUntil) return;
                Record("INSPECT STOP " + stop);
                stop++;
                settling = false;
                inspectStop = true;
                EditorApplication.isPaused = true;
                return;
            }
            float direction = stop == 0 ? -1 : 1;
            if (stop < Stops.Length && (body.position.x - Stops[stop]) * direction >= 0)
            {
                SetKeys();
                settling = true;
                settleUntil = Time.time + 0.8f;
                return;
            }
            if (player.IsGrounded && Time.time >= nextJumpAt && NeedJump(direction))
            {
                jumpUntil = Time.time + 0.08f;
                nextJumpAt = Time.time + 0.4f;
            }
            Key move = direction > 0 ? Key.D : Key.A;
            if (Time.time < jumpUntil) SetKeys(move, Key.Space);
            else SetKeys(move);
        }

        private static bool NeedJump(float direction)
        {
            // Jump the existing physical gap rather than bypassing it.
            if (direction > 0 && body.position.x > 8.05f && body.position.x < 8.7f) return true;
            Bounds bounds = player.GetComponent<CapsuleCollider2D>().bounds;
            foreach (var enemy in enemies)
            {
                if (enemy == null || enemy.IsDefeated) continue;
                float ahead = (enemy.transform.position.x - body.position.x) * direction;
                if (ahead > 0 && ahead < 1.8f && Mathf.Abs(enemy.transform.position.y - body.position.y) < 1.5f) return true;
            }
            // Climb the test platforms through normal jumping where they block the route.
            foreach (var collider in terrain)
            {
                if (collider == null || !collider.enabled || collider.isTrigger || collider.attachedRigidbody != null) continue;
                Bounds obstacle = collider.bounds;
                float ahead = direction > 0 ? obstacle.min.x - bounds.max.x : bounds.min.x - obstacle.max.x;
                if (ahead > 0 && ahead < 1.3f && obstacle.max.y > bounds.min.y + 0.2f && obstacle.min.y < bounds.max.y + 0.2f)
                    return true;
            }
            return false;
        }

        private static void VerifyViewport()
        {
            var camera = Camera.main;
            float halfY = camera.orthographicSize, halfX = halfY * camera.aspect;
            Vector3 center = camera.transform.position;
            Bounds art = background.bounds;
            if (center.x - halfX < art.min.x - 0.01f || center.x + halfX > art.max.x + 0.01f ||
                center.y - halfY < art.min.y - 0.01f || center.y + halfY > art.max.y + 0.01f)
                throw new InvalidOperationException("Visible camera edge escaped the illustration.");
        }

        private static void Record(string label)
        {
            string line = $"{label}: player={body.position}, camera={Camera.main.transform.position}, " +
                $"aspect={Camera.main.aspect:F3}, pixels={Camera.main.pixelWidth}x{Camera.main.pixelHeight}, " +
                $"size={Camera.main.orthographicSize:F2}, lives={flow.Session.Lives}, score={flow.Session.Score}, " +
                $"items={flow.Session.Items}, time={Time.time:F2}; viewport covered.\n";
            File.AppendAllText(LogPath, line);
            Debug.Log(line);
        }

        private static void SetKeys(params Key[] keys)
        {
            if (keyboard == null || !keyboard.added) return;
            // The Editor can reset keyboard state when focus changes between inspection
            // stops. Re-send the simulated controls so the walkthrough can resume.
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        }
        private static void ReleaseInput()
        {
            SetKeys();
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            keyboard = null;
        }
        private static void Cleanup()
        {
            ReleaseInput();
            EditorSession.SetBool(ActiveKey, false);
            startedGame = bound = settling = inspectStop = false;
            beginTime = 0;
            stop = 0;
            player = null; body = null; flow = null;
        }
    }
}
