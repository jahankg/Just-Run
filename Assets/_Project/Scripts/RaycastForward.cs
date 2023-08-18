using UnityEngine;

namespace JustRun
{
    /// <summary>
    /// While the left mouse button is held, shoves the rigidbody in front of this transform and
    /// presses "button" tagged objects by sending them a <c>LiftDoor</c> message.
    /// </summary>
    public class RaycastForward : MonoBehaviour
    {
        [SerializeField] private float distance = 8f;
        [SerializeField] private float intensity = 1f;

        private bool interactHeld;

        private void Update()
        {
            // Input is sampled every frame; physics is applied on the next fixed step.
            interactHeld = Input.GetMouseButton(0);
        }

        private void FixedUpdate()
        {
            if (!interactHeld)
            {
                return;
            }

            if (!Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, distance))
            {
                return;
            }

            if (hit.collider.CompareTag("button"))
            {
                hit.collider.SendMessage("LiftDoor", SendMessageOptions.DontRequireReceiver);
            }

            if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(transform.forward * intensity, ForceMode.Impulse);
            }
        }
    }
}
