using UnityEngine;

namespace JustRun
{
    /// <summary>Walks the player around using a <see cref="CharacterController"/>.</summary>
    public class Movement : MonoBehaviour
    {
        [SerializeField] private CharacterController controller;
        [SerializeField] private float walkSpeed = 12f;
        [SerializeField] private float gravity = -9.81f;

        private Vector3 velocity;

        private void Awake()
        {
            if (controller == null)
            {
                controller = GetComponent<CharacterController>();
            }
        }

        private void Update()
        {
            // Stop accumulating downward speed once we are standing on something.
            if (controller.isGrounded && velocity.y < 0f)
            {
                velocity.y = 0f;
            }

            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");

            // Move relative to the direction the player is facing.
            Vector3 move = transform.right * x + transform.forward * z;
            controller.Move(move * walkSpeed * Time.deltaTime);

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
