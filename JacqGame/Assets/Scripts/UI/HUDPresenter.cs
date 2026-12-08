using JacqGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace JacqGame.UI
{
    public sealed class HUDPresenter : MonoBehaviour
    {
        private GameSession session;
        private Text label;
        [SerializeField] private Color filledHeart = new Color(1f, 0.35f, 0.4f);
        [SerializeField] private Color emptyHeart = new Color(0.25f, 0.25f, 0.25f);
        private HeartGraphic[] hearts;
        public void Bind(GameSession source, Text target)
        {
            session = source;
            label = target;
            hearts = new HeartGraphic[session.MaximumLives];
            float size = Mathf.Min(40f, 250f / hearts.Length);
            for (int i = 0; i < hearts.Length; i++)
            {
                var item = new GameObject("Life Heart " + (i + 1), typeof(RectTransform), typeof(HeartGraphic));
                item.transform.SetParent(label.transform, false);
                var rect = item.GetComponent<RectTransform>();
                rect.anchorMin = rect.anchorMax = new Vector2(0, 0.5f);
                rect.sizeDelta = Vector2.one * size;
                rect.anchoredPosition = new Vector2(30f + i * size * 1.15f, 0);
                hearts[i] = item.GetComponent<HeartGraphic>();
                hearts[i].raycastTarget = false;
            }
            session.Changed += Refresh;
            Refresh();
        }
        private void Refresh()
        {
            label.text = $"Pontos: {session.Score}     Itens: {session.Items}";
            for (int i = 0; i < hearts.Length; i++) hearts[i].color = i < session.Lives ? filledHeart : emptyHeart;
        }
        private void OnDestroy() { if (session != null) session.Changed -= Refresh; }
    }
}
