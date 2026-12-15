using System;
using System.IO;
using JacqGame.Core;
using JacqGame.Health;
using JacqGame.Levels;
using JacqGame.Player;
using JacqGame.Collectibles;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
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
        private const string CampaignKey = "JacqGame.PresentationWalk.Campaign";
        private const string PhaseTwoKey = "JacqGame.PresentationWalk.PhaseTwo";
        private const string TimedKey = "JacqGame.PresentationWalk.Timed";
        private static bool Timed => EditorSession.GetBool(TimedKey, false);
        private static bool PhaseTwo => EditorSession.GetBool(PhaseTwoKey, false);
        private static bool Campaign => EditorSession.GetBool(CampaignKey, false);
        private static string LogPath => Timed ? "Logs/ExtendedCampaignTiming.txt" : PhaseTwo ? "Logs/PhaseTwoPanoramaWalkthrough.txt" : Campaign ? "Logs/CampaignWalkthrough.txt" : "Logs/SandboxPresentationWalkthrough.txt";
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
        private static Collectible2D campaignTarget;
        private static int campaignCollected;
        private static bool inspectedDoor;
        private static GameSession measuredSession;
        private static double phaseStartedAt;
        private static bool measuredPhase;
        private static int inspectedSection;

        [MenuItem("JacqGame/Campaign/Start Timed Campaign Walkthrough")]
        public static void StartTimed()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSession.SetBool(TimedKey, true);
            StartCampaign();
        }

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
            EditorSession.SetBool(CampaignKey, false);
            SandboxBackgroundBuilder.Apply();
            Directory.CreateDirectory("Logs");
            File.WriteAllText(LogPath, $"Presentation route: village scale 2.1, camera {SandboxBackgroundBuilder.CameraSize}; " +
                "real keyboard input, no teleports or life overrides.\n");
            EditorSession.SetBool(ActiveKey, true);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("JacqGame/Campaign/Start Campaign Walkthrough")]
        public static void StartCampaign()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(CampaignBuilder.Scenes[0]);
            EditorSession.SetBool(CampaignKey, true);
            Directory.CreateDirectory("Logs");
            File.WriteAllText(LogPath,"Campaign: real input and physical collectibles; no teleports, forced score or extra lives.\n" +
                (Timed ? "Timing profile: walking (5 units/s), jumps and all herbs; no sprint or intentional waits; Time.timeScale=1. Editor inspection pauses excluded.\n" : ""));
            EditorSession.SetBool(ActiveKey,true); EditorApplication.isPlaying=true;
        }

        [MenuItem("JacqGame/Campaign/Start Phase 2 Walkthrough")]
        public static void StartPhaseTwo()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(CampaignBuilder.Scenes[1]);
            EditorSession.SetBool(CampaignKey, true); EditorSession.SetBool(PhaseTwoKey, true);
            Directory.CreateDirectory("Logs");
            File.WriteAllText(LogPath, "Phase 2 panorama: real controls and pickups, no teleport, forced score or extra lives.\n");
            EditorSession.SetBool(ActiveKey, true); EditorApplication.isPlaying = true;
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
            if (EditorWindow.focusedWindow == null || EditorWindow.focusedWindow.GetType().Name != "GameView")
            {
                EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();
                return;
            }
            if (beginTime == 0) beginTime = EditorApplication.timeSinceStartup;
            if (EditorApplication.timeSinceStartup - beginTime > (Campaign ? 2400 : 600)) throw new InvalidOperationException("Presentation route timed out.");
            if (flow == null) flow = UnityEngine.Object.FindAnyObjectByType<LevelFlowController>();
            if (flow == null || flow.Session == null) return;
            if (!startedGame)
            {
                startedGame = true;
                if (PhaseTwo) { flow.Session.NewGame(); return; }
                flow.StartGame();
                flow = null;
                return;
            }
            if (flow.IsLoading) return;
            if (PhaseTwo && SceneManager.GetActiveScene().path == CampaignBuilder.Scenes[2])
            {
                File.AppendAllText(LogPath, "SUCCESS: phase 2 exit loaded PalaceReturn; no victory shown.\n");
                ReleaseInput(); EditorSession.SetBool(ActiveKey, false); EditorApplication.isPaused = true; return;
            }
            if (bound && player == null)
            {
                ReleaseInput(); bound = false; settling = false; nextJumpAt = 0;
            }
            if (!bound)
            {
                player = UnityEngine.Object.FindAnyObjectByType<PlayerController2D>();
                if (player == null) return;
                body = player.GetComponent<Rigidbody2D>();
                background = (GameObject.Find(PhaseTwoBackgroundBuilder.BackgroundName) ?? GameObject.Find("Background_Village")).GetComponent<SpriteRenderer>();
                terrain = UnityEngine.Object.FindObjectsByType<Collider2D>();
                enemies = UnityEngine.Object.FindObjectsByType<EnemyContact2D>();
                keyboard = InputSystem.AddDevice<Keyboard>("Sandbox presentation validation keyboard");
                bound = true;
                phaseStartedAt = Time.timeAsDouble; measuredPhase = false; inspectedSection = 0;
                if (measuredSession != null) measuredSession.Changed -= MeasureCompletion;
                measuredSession = flow.Session; measuredSession.Changed += MeasureCompletion;
                Record("START");
                if (Campaign)
                {
                    campaignCollected=0; campaignTarget=null;
                    Record("PHASE " + SceneManager.GetActiveScene().name + " / " + player.GetComponent<CharacterAppearance>().Definition.DisplayName);
                    EditorApplication.isPaused=true; return;
                }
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
            if (Campaign) { WalkCampaign(); return; }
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
            if (stop == 2 && Time.time < jumpUntil) SetKeys(move, Key.LeftShift, Key.Space);
            else if (stop == 2) SetKeys(move, Key.LeftShift);
            else if (Time.time < jumpUntil) SetKeys(move, Key.Space);
            else SetKeys(move);
        }

        private static void WalkCampaign()
        {
            if (campaignTarget != null && !campaignTarget.gameObject.activeSelf)
            {
                campaignCollected++; campaignTarget=null;
                Record("COLLECTED " + campaignCollected + "; objective=" + flow.Objective.Progress + "/" + flow.Objective.Required);
                if (!Timed && (campaignCollected == 2 || campaignCollected == 5 || PhaseTwo && campaignCollected == 3))
                {
                    SetKeys(); EditorApplication.isPaused=true; return;
                }
            }
            if (campaignTarget == null)
                campaignTarget = UnityEngine.Object.FindObjectsByType<Collectible2D>()
                    .Where(c=>new SerializedObject(c).FindProperty("itemCount").intValue>0)
                    .OrderBy(c=>Mathf.Abs(c.transform.position.x-body.position.x)).FirstOrDefault();
            float exitX = GameObject.Find("Level Exit").transform.position.x;
            if (Timed)
            {
                float spawnX = GameObject.Find("Initial Spawn").transform.position.x;
                int section = Mathf.Min(3, Mathf.FloorToInt((body.position.x - spawnX) / (exitX - spawnX) * 4));
                if (section > inspectedSection)
                {
                    inspectedSection = section; Record("SECTION " + (section + 1));
                }
            }
            float targetX = campaignTarget != null ? campaignTarget.transform.position.x : exitX + 0.2f;
            if (PhaseTwo && campaignTarget == null && body.position.x > exitX - 1.8f && !inspectedDoor)
            {
                inspectedDoor = true; SetKeys(); Record("RIGHT PALACE APPROACH"); EditorApplication.isPaused = true; return;
            }
            if (campaignTarget == null && !flow.CanCompleteLevel) throw new InvalidOperationException("All herbs visited but objective is incomplete.");
            if (campaignTarget == null && flow.AtBench) { SetKeys(Key.E); return; }
            float delta=targetX-body.position.x;
            if (campaignTarget != null && Mathf.Abs(delta)<0.12f) { SetKeys(); return; }
            float direction=Mathf.Sign(delta);
            if (player.IsGrounded && Time.time>=nextJumpAt && NeedJump(direction))
            { jumpUntil=Time.time+0.08f; nextJumpAt=Time.time+0.4f; }
            Key move=direction>0 ? Key.D : Key.A;
            if (Time.time<jumpUntil) SetKeys(move,Key.Space); else SetKeys(move);
        }

        private static bool NeedJump(float direction)
        {
            // The former physical gap X=9..12 is now solid village ground.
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
                if (collider == null || !collider.enabled || collider.attachedRigidbody != null) continue;
                bool danger = collider.GetComponent<DamageSource2D>() != null && collider.name != "Fall damage zone";
                if (collider.isTrigger && !danger) continue;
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
            var visuals = background.GetComponentsInChildren<SpriteRenderer>().Where(r => r.enabled).ToArray();
            Bounds art = visuals.Length > 0 ? visuals[0].bounds : background.bounds;
            foreach (var visual in visuals) art.Encapsulate(visual.bounds);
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
            var energy = player.GetComponent<PlayerEnergy>();
            var life = player.GetComponent<PlayerLifeController>();
            if (energy != null) line += $"Energy={energy.Current:F1}/{energy.Maximum}, checkpoint={life.RespawnPoint}; " +
                $"remaining energy vials={CountEnergyVials()}.\n";
            if (Campaign && flow.Objective != null) line += $"Scene={SceneManager.GetActiveScene().name}; " +
                $"character={player.GetComponent<CharacterAppearance>().Definition.DisplayName}; objective={flow.Objective.Progress}/{flow.Objective.Required}.\n";
            File.AppendAllText(LogPath, line);
            Debug.Log(line);
        }

        private static void MeasureCompletion()
        {
            if (!Timed || !bound || measuredPhase || flow == null || !flow.Session.IsLevelCommitted) return;
            measuredPhase = true;
            double seconds = Time.timeAsDouble - phaseStartedAt;
            File.AppendAllText(LogPath, $"COMPLETED {SceneManager.GetActiveScene().name}: {seconds:F2} seconds of Play Mode at Time.timeScale=1; " +
                $"lives={flow.Session.Lives}, total score={flow.Session.Score}, collected this phase={campaignCollected}.\n");
        }

        private static int CountEnergyVials()
        {
            int count = 0;
            foreach (var pickup in UnityEngine.Object.FindObjectsByType<JacqGame.Collectibles.Collectible2D>())
                if (new SerializedObject(pickup).FindProperty("energyAmount").floatValue > 0) count++;
            return count;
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
            campaignTarget=null; campaignCollected=0; EditorSession.SetBool(CampaignKey,false);
            inspectedDoor = false; EditorSession.SetBool(PhaseTwoKey, false);
            if (measuredSession != null) measuredSession.Changed -= MeasureCompletion;
            measuredSession = null; EditorSession.SetBool(TimedKey, false);
        }
    }
}
