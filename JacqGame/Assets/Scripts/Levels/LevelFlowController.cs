using System.Collections;
using JacqGame.CameraSystem;
using JacqGame.Core;
using JacqGame.Health;
using JacqGame.Input;
using JacqGame.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace JacqGame.Levels
{
    public sealed class LevelFlowController : MonoBehaviour
    {
        [Tooltip("Ordered scene paths from Build Profiles. Supports 3 to 5 future levels; Sandbox alone ends in victory.")]
        [SerializeField] private string[] levelScenes = { "Assets/Scenes/Sandbox/Sandbox.unity" };
        [SerializeField] private PlayerLifeController player;
        [SerializeField] private Transform initialSpawn;
        [SerializeField] private CameraFollow2D followCamera;
        [SerializeField] private Rect cameraBounds = new Rect(-12f, -6f, 36f, 18f);
        [SerializeField] private GameSession session;
        [SerializeField, Min(1)] private int startingLives = 3;
        public GameSession Session => session;
        public bool IsLoading { get; private set; }
        private InputAction pause;

        private void Awake()
        {
            // Resolve only at scene composition; no per-frame global lookups or static references.
            if (session == null) session = FindAnyObjectByType<GameSession>();
            if (session == null)
            {
                session = new GameObject("Game Session").AddComponent<GameSession>();
                session.ConfigureStartingLives(startingLives);
            }
            session.Changed += ApplyState;
            player.Initialize(session, initialSpawn.position);
            player.Respawned += OnRespawn;
            followCamera.ConfigureBounds(cameraBounds);
            pause = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            pause.AddBinding("<Gamepad>/start");
            pause.performed += TogglePause;
            pause.Enable();
            session.SetState(session.State);
        }

        private void OnRespawn() { followCamera.Snap(); }
        private void TogglePause(InputAction.CallbackContext context)
        {
            if (IsLoading) return;
            if (session.State == SessionState.Playing) session.SetState(SessionState.Paused);
            else if (session.State == SessionState.Paused) Resume();
        }
        public void Resume() { if (!IsLoading) session.SetState(SessionState.Playing); }
        public void StartGame()
        {
            if (IsLoading) return;
            session.NewGame();
            Load(levelScenes[0], true);
        }
        public void RestartLevel()
        {
            if (IsLoading || session.Lives <= 0) return;
            session.SetState(SessionState.Playing);
            Load(SceneManager.GetActiveScene().path, true);
        }
        public void ReturnToMenu()
        {
            if (IsLoading) return;
            session.SetState(SessionState.Menu);
            Load(levelScenes[0], true);
        }
        public void CompleteLevel()
        {
            if (IsLoading || !session.CompleteLevel()) return;
            int index = System.Array.IndexOf(levelScenes, SceneManager.GetActiveScene().path);
            if (index < 0)
            {
                Debug.LogError("Current scene is absent from the level sequence.", this);
                session.SetState(SessionState.Victory);
                return;
            }
            if (index + 1 >= levelScenes.Length) session.SetState(SessionState.Victory);
            else Load(levelScenes[index + 1], true);
        }

        private void Load(string path, bool resetLevel)
        {
            if (!Application.CanStreamedLevelBeLoaded(path))
            {
                Debug.LogError("Add this scene to Build Profiles before loading: " + path, this);
                session.SetState(SessionState.Paused);
                return;
            }
            IsLoading = true;
            ApplyState();
            StartCoroutine(LoadScene(path, resetLevel));
        }
        private IEnumerator LoadScene(string path, bool resetLevel)
        {
            // Reset before activation, so the new scene's HUD always sees the correct totals.
            if (resetLevel) session.ResetLevel();
            yield return SceneManager.LoadSceneAsync(path);
        }
        private void ApplyState()
        {
            bool playing = session.State == SessionState.Playing && !IsLoading;
            player.GetComponent<PlayerInputReader>().enabled = playing;
            player.GetComponent<PlayerController2D>().enabled = playing;
            player.GetComponent<Rigidbody2D>().simulated = playing;
        }
        private void OnDestroy()
        {
            if (session != null) session.Changed -= ApplyState;
            if (player != null) player.Respawned -= OnRespawn;
            pause?.Dispose();
        }
    }
}
