using UnityEngine;

namespace JacqGame.Player
{
    // Only the visual child moves. The physics body and trigger stay on the parent.
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class EnemyVisual2D : MonoBehaviour
    {
        [SerializeField] private Sprite moving;
        [SerializeField] private Sprite defeated;
        private EnemyContact2D contact;
        private Rigidbody2D body;
        private SpriteRenderer art;
        private Sprite idle;
        private Vector3 rest;
        private float previousX;
        private bool walking;
        private bool flying;

        private void Awake()
        {
            contact = GetComponentInParent<EnemyContact2D>();
            body = contact.GetComponent<Rigidbody2D>();
            art = GetComponent<SpriteRenderer>();
            idle = art.sprite;
            rest = transform.localPosition;
            flying = contact.GetComponent<AirPatrolEnemy2D>() != null;
            previousX = body.position.x;
            contact.Defeated += ShowDefeat;
        }

        private void FixedUpdate()
        {
            float x = body.position.x;
            float delta = x - previousX;
            previousX = x;
            walking = Mathf.Abs(delta) > 0.0001f;
            if (walking) art.flipX = delta < 0;
        }

        private void LateUpdate()
        {
            art.sprite = walking || flying ? moving : idle;
            // Stepped vertical motion keeps the feet close to the floor.
            float phase = Time.time * (flying ? 8f : 18f);
            float lift = flying ? 0.06f * Mathf.Sin(phase) :
                walking ? 0.035f * Mathf.Abs(Mathf.Sin(phase)) : 0f;
            transform.localPosition = rest + Vector3.up * (Mathf.Round(lift * art.sprite.pixelsPerUnit)
                / art.sprite.pixelsPerUnit / transform.parent.lossyScale.y);
        }

        private void ShowDefeat()
        {
            // EnemyContact2D already disabled damage, movement and all renderers.
            enabled = false;
            transform.localPosition = rest;
            art.sprite = defeated;
            art.enabled = true;
            Invoke(nameof(Hide), 0.6f);
        }

        private void Hide() => art.enabled = false;

        private void OnDestroy()
        {
            if (contact != null) contact.Defeated -= ShowDefeat;
        }
    }
}
