using UnityEngine;

namespace JustRun
{
    /// <summary>
    /// Hover effect: while something is within <see cref="distance"/> below this object,
    /// it gets an upward impulse every physics step.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PhysicsLevitate : MonoBehaviour
    {
        [SerializeField] private float intensity = 1f;
        [SerializeField] private float distance = 5f;

        private Rigidbody body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            // The ray starts inside our own collider, which raycasts ignore by default.
            if (Physics.Raycast(transform.position, Vector3.down, distance))
            {
                body.AddForce(Vector3.up * intensity, ForceMode.Impulse);
            }
        }
    }
}
