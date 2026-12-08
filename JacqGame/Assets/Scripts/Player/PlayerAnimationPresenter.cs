using JacqGame.Health;
using UnityEngine;

namespace JacqGame.Player
{
    [RequireComponent(typeof(PlayerController2D))]
    public sealed class PlayerAnimationPresenter : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        private PlayerController2D motor;
        private Rigidbody2D body;
        private PlayerLifeController life;
        private void Awake()
        {
            motor = GetComponent<PlayerController2D>();
            body = GetComponent<Rigidbody2D>();
            life = GetComponent<PlayerLifeController>();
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
            animator.SetFloat("Speed", Mathf.Abs(body.linearVelocity.x));
            animator.SetFloat("VerticalSpeed", body.linearVelocity.y);
            animator.SetBool("Grounded", motor.IsGrounded);
            animator.SetBool("Running", motor.IsRunning);
            animator.SetBool("Climbing", motor.IsClimbing);
        }
        private void Jump() { if (animator != null) animator.SetTrigger("Jump"); }
        private void Damage() { if (animator != null) animator.SetTrigger("Damage"); }
        private void Death() { if (animator != null) animator.SetTrigger("Death"); }
    }
}
