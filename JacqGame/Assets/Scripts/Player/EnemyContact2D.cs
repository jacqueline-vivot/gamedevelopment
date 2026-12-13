using System;
using JacqGame.Core;
using JacqGame.Health;
using UnityEngine;
using UnityEngine.Events;

namespace JacqGame.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D), typeof(Rigidbody2D))]
    public sealed class EnemyContact2D : MonoBehaviour
    {
        [SerializeField] private bool canBeStomped = true;
        [SerializeField, Min(1)] private int contactDamage = 1;
        public int ContactDamage => Mathf.Max(1, contactDamage);
        [SerializeField, Min(0)] private int defeatScore = 200;
        [SerializeField, Min(0.1f)] private float bounceSpeed = 8f;
        [SerializeField, Min(0)] private float topTolerance = 0.2f;
        [SerializeField, Min(0)] private float minimumFallSpeed = 0.1f;
        [SerializeField] private UnityEvent onDefeated = new UnityEvent();
        public event Action Defeated;
        public bool IsDefeated { get; private set; }
        private BoxCollider2D hitbox;

        private void Awake() { hitbox = GetComponent<BoxCollider2D>(); }
        private void OnTriggerEnter2D(Collider2D other) => Contact(other);
        private void OnTriggerStay2D(Collider2D other) => Contact(other);

        private void Contact(Collider2D other)
        {
            var life = other.GetComponentInParent<PlayerLifeController>();
            if (IsDefeated || life == null || life.Session == null || life.Session.State != SessionState.Playing) return;
            var motor = life.GetComponent<PlayerController2D>();
            var body = life.GetComponent<Rigidbody2D>();
            Bounds enemy = hitbox.bounds;
            Bounds player = other.bounds;
            bool fromAbove = body.linearVelocity.y < -minimumFallSpeed &&
                motor.PreviousFeetY >= enemy.max.y - topTolerance && player.center.y > enemy.max.y &&
                player.center.x >= enemy.min.x && player.center.x <= enemy.max.x;
            if (canBeStomped && fromAbove)
            {
                IsDefeated = true; // Guard before events and other colliders from this physics step.
                hitbox.enabled = false;
                life.Session.AddScore(defeatScore);
                motor.Bounce(bounceSpeed);
                foreach (var visual in GetComponentsInChildren<SpriteRenderer>()) visual.enabled = false;
                var movement = GetComponent<EnemyGroundMovement2D>();
                if (movement != null) movement.enabled = false;
                onDefeated.Invoke();
                Defeated?.Invoke();
                // Inactive enemies are reset by scene reload; scene audio observes the event.
            }
            else life.TakeDamage(enemy.center, false, ContactDamage);
        }

        private void Reset()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        }
    }
}
