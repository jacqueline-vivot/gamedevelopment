using JacqGame.Core;
using JacqGame.Levels;
using JacqGame.Player;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace JacqGame.UI
{
    public sealed class SessionUI : MonoBehaviour
    {
        [SerializeField] private LevelFlowController flow;
        [SerializeField] private GameAudio audioService;
        [SerializeField] private PlayerEnergy playerEnergy;
        private GameSession session;
        private GameObject panel, shade;
        private Text title, volumes, prompt, caption;
        private GameObject ending;
        private Button start, resume, restart, menu;
        private Font font;
        private SessionState? lastState;

        private void Start()
        {
            session = flow.Session;
            audioService.BindSession(session);
            font = Resources.Load<Font>("Spectral-SemiBold");
            var canvasObject = new GameObject("Sandbox Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
            var hud = Label(canvasObject.transform, "HUD", new Vector2(0, 315), new Vector2(1200, 50), 28);
            // Keep life icons inside the viewport even in a short, wide Game View.
            var hudRect = hud.rectTransform;
            hudRect.anchorMin = new Vector2(0, 1);
            hudRect.anchorMax = Vector2.one;
            hudRect.sizeDelta = new Vector2(-40, 60);
            hudRect.anchoredPosition = new Vector2(0, -35);
            gameObject.AddComponent<HUDPresenter>().Bind(session, hud, playerEnergy, flow.Objective, flow.LevelTitle, flow.HasBench);
            Label(canvasObject.transform, "A/D ou setas: mover | Shift: correr | Espaço: pular | W/S: escalar | ESC: pausa",
                new Vector2(0, -330), new Vector2(1230, 40), 20);
            shade = new GameObject("Menu backdrop", typeof(RectTransform), typeof(Image));
            Place(shade, canvasObject.transform, Vector2.zero, Vector2.zero);
            var full = (RectTransform)shade.transform;
            full.anchorMin = Vector2.zero;
            full.anchorMax = Vector2.one;
            shade.GetComponent<Image>().color = new Color(0.09f, 0.04f, 0.08f, 0.65f);
            panel = new GameObject("Session Panel", typeof(RectTransform), typeof(Image));
            Place(panel, shade.transform, Vector2.zero, new Vector2(690, 596));
            panel.GetComponent<Image>().sprite = Resources.Load<Sprite>("PalaceFrame");
            panel.AddComponent<Shadow>().effectDistance = new Vector2(3, -6);
            title = Label(panel.transform, "JacqGame", new Vector2(0, 205), new Vector2(390, 82), 54);
            title.color = new Color32(103, 32, 40, 255);
            title.resizeTextForBestFit = true; title.resizeTextMinSize = 18; title.resizeTextMaxSize = 54;
            caption = Label(panel.transform, "O antídoto do palácio", new Vector2(0, 107), new Vector2(480, 50), 25);
            caption.color = new Color32(93, 54, 42, 255);
            start = Button(panel.transform, "Iniciar nova partida", 45, flow.StartGame);
            resume = Button(panel.transform, "Continuar", 105, flow.Resume);
            restart = Button(panel.transform, "Reiniciar fase", 45, flow.RestartLevel);
            menu = Button(panel.transform, "Menu inicial", -15, flow.ReturnToMenu);
            volumes = Label(panel.transform, "", new Vector2(0, -105), new Vector2(600, 40), 20);
            volumes.color = new Color32(92, 48, 39, 255);
            Button(panel.transform, "Música -", -150, () => Volume(true, -0.1f), -104, 155);
            Button(panel.transform, "Música +", -150, () => Volume(true, 0.1f), 104, 155);
            Button(panel.transform, "Efeitos -", -210, () => Volume(false, -0.1f), -104, 155);
            Button(panel.transform, "Efeitos +", -210, () => Volume(false, 0.1f), 104, 155);
            if (flow.HasBench)
            {
                prompt = Label(canvasObject.transform, "Story prompt", new Vector2(0, -225), new Vector2(1000, 56), 25);
                prompt.gameObject.AddComponent<Outline>().effectDistance = new Vector2(2, -2);
                ending = new GameObject("Antidote result", typeof(RectTransform));
                Place(ending, panel.transform, new Vector2(0, 109), new Vector2(540, 90));
                var bottle = new GameObject("Antidote", typeof(RectTransform), typeof(Image));
                Place(bottle, ending.transform, new Vector2(-214, 0), new Vector2(60, 75));
                bottle.GetComponent<Image>().sprite = flow.Antidote;
                Label(ending.transform, "Maomao e Jinshi prepararam o antídoto\ne salvaram a pessoa envenenada!",
                    new Vector2(35, 0), new Vector2(410, 82), 20).color = caption.color;
            }
            if (EventSystem.current == null)
            {
                var events = new GameObject("Sandbox EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                events.transform.SetParent(transform, false);
            }
            session.Changed += Refresh;
            Refresh();
        }

        private void LateUpdate()
        {
            if (shade.activeSelf)
            {
                var size = ((RectTransform)shade.transform).rect.size;
                panel.transform.localScale = Vector3.one * Mathf.Min(1, size.x / 710f, size.y / 616f);
            }
            if (prompt == null) return;
            if (session.State != SessionState.Playing || flow.IsLoading) prompt.text = "";
            else if (flow.AtBench)
            {
                int missing = flow.Objective.Required - flow.Objective.Progress;
                prompt.text = missing == 0 ? "Pressione E para preparar o antídoto" :
                    missing == 1 ? "Falta 1 raiz para o antídoto" : $"Faltam {missing} raízes para o antídoto";
            }
            else prompt.text = flow.NearJinshi ? "Jinshi: Voltei com as flores para o antídoto, Maomao!" : "";
        }

        private void Volume(bool music, float delta)
        {
            if (music) audioService.SetMusicVolume(audioService.MusicVolume + delta);
            else audioService.SetEffectsVolume(audioService.EffectsVolume + delta);
            Refresh();
        }
        private void Refresh()
        {
            var state = session.State;
            shade.SetActive(state != SessionState.Playing);
            caption.gameObject.SetActive(state == SessionState.Menu || state == SessionState.GameOver);
            caption.text = state == SessionState.Menu ? "O antídoto do palácio" : $"Pontuação final: {session.Score}";
            ((RectTransform)start.transform).anchoredPosition = new Vector2(0, state == SessionState.Menu ? 28 : 45);
            if (ending != null) ending.SetActive(state == SessionState.Victory);
            title.text = state switch
            {
                SessionState.Menu => "JacqGame",
                SessionState.Paused => "Pausa",
                SessionState.GameOver => "Fim de jogo",
                SessionState.Victory => flow.HasBench ? "Vitória! Antídoto preparado!" : "Vitória!",
                _ => "JacqGame"
            };
            start.gameObject.SetActive(state == SessionState.Menu || state == SessionState.GameOver || state == SessionState.Victory);
            resume.gameObject.SetActive(state == SessionState.Paused);
            restart.gameObject.SetActive(state == SessionState.Paused);
            menu.gameObject.SetActive(state != SessionState.Menu);
            volumes.text = $"Música: {audioService.MusicVolume:P0}    Efeitos: {audioService.EffectsVolume:P0}";
            if (state != lastState && shade.activeSelf && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject((state == SessionState.Paused ? resume : start).gameObject);
            lastState = state;
        }
        private Text Label(Transform parent, string text, Vector2 position, Vector2 size, int fontSize)
        {
            var item = new GameObject(text, typeof(RectTransform), typeof(Text));
            Place(item, parent, position, size);
            var label = item.GetComponent<Text>();
            label.font = font;
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(1f, 0.92f, 0.73f);
            label.raycastTarget = false;
            return label;
        }
        private Button Button(Transform parent, string text, float y, UnityAction action, float x = 0, float width = 380)
        {
            var item = new GameObject(text, typeof(RectTransform), typeof(Image), typeof(Button));
            Place(item, parent, new Vector2(x, y), new Vector2(width, 48));
            var face = item.GetComponent<Image>();
            face.sprite = Resources.Load<Sprite>("Plaque" + (int)width);
            face.color = width > 200 ? new Color32(32, 89, 76, 255) : new Color32(119, 44, 47, 255);
            var trim = new GameObject("Gold trim", typeof(RectTransform), typeof(Image));
            Place(trim, item.transform, Vector2.zero, new Vector2(width, 48));
            trim.GetComponent<Image>().sprite = Resources.Load<Sprite>("Trim" + (int)width);
            trim.GetComponent<Image>().raycastTarget = false;
            Label(item.transform, text, Vector2.zero, new Vector2(width, 48), 22);
            var button = item.GetComponent<Button>();
            button.targetGraphic = face;
            var colors = button.colors;
            colors.highlightedColor = new Color(1.25f, 1.25f, 1.25f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
            button.onClick.AddListener(action);
            return button;
        }
        private static void Place(GameObject item, Transform parent, Vector2 position, Vector2 size)
        {
            item.transform.SetParent(parent, false);
            var rect = item.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
        private void OnDestroy() { if (session != null) session.Changed -= Refresh; }
    }
}
