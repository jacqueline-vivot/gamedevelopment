using UnityEngine;

namespace JacqGame.CameraSystem
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 1.5f, -10f);
        [SerializeField, Min(0.001f)] private float smoothTime = 0.18f;
        private Vector3 velocity;

        private void OnEnable()
        {
            velocity = Vector3.zero;
            if (target != null)
                transform.position = target.position + offset;
        }

        private void LateUpdate()
        {
            if (target != null)
                transform.position = Vector3.SmoothDamp(transform.position,
                    target.position + offset, ref velocity, smoothTime);
        }
    }
}
