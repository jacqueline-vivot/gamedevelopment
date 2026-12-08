using JacqGame.Health;
using JacqGame.Input;
using UnityEngine;

namespace JacqGame.Player
{
    [RequireComponent(typeof(PlayerController2D))]
    public sealed class PlayerAnimationPresenter : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private SpriteRenderer visual;
        [SerializeField, Min(0f)] private float hurtPoseSeconds = 0.35f;
        private float hurtUntil;
        private PlayerController2D motor;
        private Rigidbody2D body;
        private PlayerLifeController life;
        private PlayerInputReader input;
        private void Awake()
        {
            motor = GetComponent<PlayerController2D>();
            body = GetComponent<Rigidbody2D>();
            life = GetComponent<PlayerLifeController>();
            input = GetComponent<PlayerInputReader>();
        }
        private void OnEnable()
        {
            motor.Jumped += Jump;
            if (life != null) { life.Damaged += Damage; life.Died += Death; }
        }
        private void OnDisable()
        {
            motor.Jumped -= Jump;
            if (life != null) { life.Damaged -= Damage; life.Died -= Death; }
        }
        private void Update()
        {
            if (animator == null) return;
            // Flip only the art. The Rigidbody2D, collider and root transform stay intact.
            if (visual != null && input != null && Mathf.Abs(input.Move.x) > 0.1f)
                visual.flipX = input.Move.x < 0;
            animator.SetFloat("Speed", Mathf.Abs(body.linearVelocity.x));
            animator.SetFloat("VerticalSpeed", body.linearVelocity.y);
            animator.SetBool("Grounded", motor.IsGrounded);
            animator.SetBool("Running", motor.IsRunning);
            animator.SetBool("Climbing", motor.IsClimbing);
            animator.SetBool("Hurt", Time.time < hurtUntil);
        }
        private void Jump() { if (animator != null) animator.SetTrigger("Jump"); }
        private void Damage()
        {
            hurtUntil = Time.time + hurtPoseSeconds;
            if (animator != null) animator.SetTrigger("Damage");
        }
        private void Death() { if (animator != null) animator.SetTrigger("Death"); }
    }
}
