using System.Collections.Generic;
using JacqGame.Input;
using UnityEngine;

namespace JacqGame.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D), typeof(PlayerInputReader))]
    public sealed class PlayerController2D : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float walkSpeed = 5f;
        [SerializeField, Min(0f)] private float runSpeed = 8f;
        [SerializeField, Min(0f)] private float climbSpeed = 4f;

        [Header("Jump and gravity")]
        [Tooltip("Vertical impulse in N.s. With mass 1, this is also the initial vertical speed.")]
        [SerializeField, Min(0.01f)] private float jumpImpulse = 12f;
        [SerializeField, Min(0f)] private float gravityScale = 3f;
        [SerializeField, Min(0f)] private float coyoteTime = 0.12f;
        [SerializeField, Min(0f)] private float jumpBuffer = 0.15f;

        [Header("Ground detection")]
        [SerializeField] private LayerMask groundLayers = Physics2D.DefaultRaycastLayers;
        [SerializeField, Min(0.001f)] private float groundCheckDistance = 0.06f;
        [SerializeField, Range(0f, 1f)] private float minimumGroundNormalY = 0.65f;

        private readonly List<RaycastHit2D> groundHits = new List<RaycastHit2D>(8);
        private readonly List<Collider2D> overlaps = new List<Collider2D>(8);
        private Rigidbody2D body;
        private CapsuleCollider2D bodyCollider;
        private PlayerInputReader input;
        private PlayerEnergy energy;
        private bool sprinting;
        private double lastGroundedAt = double.NegativeInfinity;
        private bool climbRequiresRelease;
        private double externalMotionUntil;
        public float PreviousFeetY { get; private set; }

        public void ApplyKnockback(Vector2 velocity, float controlLockSeconds)
        {
            ResetMotion();
            climbRequiresRelease = true;
            body.linearVelocity = velocity;
            externalMotionUntil = Time.timeAsDouble + Mathf.Max(Time.fixedDeltaTime, controlLockSeconds);
        }

        public void Bounce(float verticalSpeed)
        {
            ApplyKnockback(new Vector2(body.linearVelocity.x, verticalSpeed), 0.06f);
            Jumped?.Invoke();
        }

        public bool IsGrounded { get; private set; }
        public bool IsClimbing { get; private set; }
        public event System.Action Jumped;
        public bool IsRunning => sprinting && Mathf.Abs(body.linearVelocity.x) > 0.1f;

        public void Teleport(Vector2 position)
        {
            ResetMotion();
            body.position = position;
            transform.position = new Vector3(position.x, position.y, transform.position.z);
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<CapsuleCollider2D>();
            input = GetComponent<PlayerInputReader>();
            energy = GetComponent<PlayerEnergy>();
            body.constraints |= RigidbodyConstraints2D.FreezeRotation;
            body.gravityScale = gravityScale;
        }

        private void FixedUpdate()
        {
            PreviousFeetY = bodyCollider.bounds.min.y;
            if (!input.isActiveAndEnabled)
            {
                ResetMotion();
                return;
            }

            // Do not overwrite the impact velocity with input on the next physics tick.
            if (Time.timeAsDouble < externalMotionUntil)
            {
                sprinting = false;
                if (energy != null) energy.Tick(Time.fixedDeltaTime, false);
                return;
            }

            Vector2 movement = input.Move;
            IsGrounded = CheckGround();
            bool inClimbArea = CheckClimbArea();

            if (!inClimbArea || Mathf.Abs(movement.y) < 0.1f)
                climbRequiresRelease = false;

            if (!inClimbArea)
                IsClimbing = false;
            else if (!climbRequiresRelease && Mathf.Abs(movement.y) >= 0.1f)
                IsClimbing = true;

            if (IsGrounded && !IsClimbing)
                lastGroundedAt = Time.timeAsDouble;

            body.gravityScale = IsClimbing ? 0f : gravityScale;
            sprinting = input.SprintHeld && Mathf.Abs(movement.x) > 0.1f && !IsClimbing && (energy == null || energy.CanSprint);
            float speed = sprinting ? runSpeed : walkSpeed;
            if (energy != null) energy.Tick(Time.fixedDeltaTime, sprinting && Mathf.Abs(body.linearVelocity.x) > 0.1f);
            body.linearVelocity = new Vector2(movement.x * speed,
                IsClimbing ? movement.y * climbSpeed : body.linearVelocity.y);

            bool canJump = IsClimbing || IsGrounded || Time.timeAsDouble - lastGroundedAt <= coyoteTime;
            if (canJump && input.HasBufferedJump(jumpBuffer))
            {
                climbRequiresRelease = IsClimbing;
                IsClimbing = false;
                IsGrounded = false;
                lastGroundedAt = double.NegativeInfinity;
                input.ClearJump();
                body.gravityScale = gravityScale;
                body.linearVelocity = new Vector2(body.linearVelocity.x, 0f);
                body.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
                Jumped?.Invoke();
            }
        }

        private bool CheckGround()
        {
            // An ascending player must not regain a jump from the cast's tolerance.
            if (body.linearVelocity.y > 0.1f)
                return false;

            var filter = new ContactFilter2D();
            filter.SetLayerMask(groundLayers);
            filter.useTriggers = false;
            body.Cast(Vector2.down, filter, groundHits, groundCheckDistance);
            foreach (RaycastHit2D hit in groundHits)
            {
                // Side walls, ceilings and climb triggers never count as ground.
                if (hit.normal.y >= minimumGroundNormalY)
                    return true;
            }
            return false;
        }

        private bool CheckClimbArea()
        {
            // Query overlaps instead of counting callbacks: supports overlapping areas,
            // disabled/destroyed triggers and a player initially placed inside an area.
            var filter = new ContactFilter2D { useTriggers = true };
            bodyCollider.Overlap(filter, overlaps);
            foreach (Collider2D overlap in overlaps)
            {
                if (overlap.isTrigger && overlap.TryGetComponent(out ClimbArea2D area) && area.isActiveAndEnabled)
                    return true;
            }
            return false;
        }

        private void ResetMotion()
        {
            sprinting = false;
            IsGrounded = IsClimbing = false;
            climbRequiresRelease = false;
            externalMotionUntil = 0;
            lastGroundedAt = double.NegativeInfinity;
            if (input != null)
                input.ClearJump();
            if (body != null)
            {
                body.gravityScale = gravityScale;
                body.linearVelocity = Vector2.zero;
            }
        }

        private void OnDisable() => ResetMotion();

        private void OnApplicationFocus(bool focus)
        {
            if (!focus)
                ResetMotion();
        }
    }
}
