using System.Collections.Generic;
using UnityEngine;

namespace JacqGame.Player
{
    // Shared horizontal locomotion/sensors for patrol and chase on flat platforms.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class EnemyGroundMovement2D : MonoBehaviour
    {
        [SerializeField] private LayerMask terrainLayers = Physics2D.DefaultRaycastLayers;
        [SerializeField, Min(0.01f)] private float wallLookAhead = 0.12f;
        [SerializeField, Min(0.01f)] private float edgeLookAhead = 0.12f;
        [SerializeField, Min(0.01f)] private float groundProbeDepth = 0.3f;
        private Rigidbody2D body;
        private BoxCollider2D shape;
        private readonly List<RaycastHit2D> hits = new List<RaycastHit2D>(8);

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            shape = GetComponent<BoxCollider2D>();
        }

        public bool TryMove(float direction, float speed)
        {
            if (!isActiveAndEnabled || Mathf.Abs(direction) < 0.01f || speed <= 0) return false;
            direction = Mathf.Sign(direction);
            float step = speed * Time.fixedDeltaTime;
            var filter = new ContactFilter2D();
            filter.SetLayerMask(terrainLayers);
            filter.useTriggers = false;
            shape.Cast(Vector2.right * direction, filter, hits, step + wallLookAhead);
            foreach (var hit in hits)
                if (IsTerrain(hit.collider) && hit.normal.x * direction < -0.5f) return false;

            Bounds bounds = shape.bounds;
            Vector2 probe = new Vector2(bounds.center.x + direction * (bounds.extents.x + edgeLookAhead + step), bounds.min.y + 0.1f);
            Physics2D.Raycast(probe, Vector2.down, filter, hits, groundProbeDepth + 0.1f);
            bool supported = false;
            foreach (var hit in hits)
                if (IsTerrain(hit.collider) && hit.normal.y >= 0.5f) { supported = true; break; }
            if (!supported) return false;
            body.MovePosition(body.position + Vector2.right * (direction * step));
            return true;
        }

        private bool IsTerrain(Collider2D collider)
        {
            return collider != null && collider != shape &&
                (collider.attachedRigidbody == null || collider.attachedRigidbody.bodyType == RigidbodyType2D.Static);
        }
        private void Reset()
        {
            var rigidbody = GetComponent<Rigidbody2D>();
            rigidbody.bodyType = RigidbodyType2D.Kinematic;
            rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
            rigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }
}
