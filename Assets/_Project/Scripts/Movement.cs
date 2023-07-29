using UnityEngine;

namespace JustRun
{
    /// <summary>Walks, sprints and jumps the player around using a <see cref="CharacterController"/>.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class Movement : MonoBehaviour
    {
        [SerializeField] private CharacterController controller;
        [SerializeField] private float walkSpeed = 12f;
        [SerializeField] private float sprintSpeed = 18f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float jumpHeight = 1f;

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
            bool grounded = controller.isGrounded;

            // Stop accumulating downward speed once we are standing on something.
            if (grounded && velocity.y < 0f)
            {
                velocity.y = 0f;
            }

            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");
            float speed = Input.GetButton("Sprint") ? sprintSpeed : walkSpeed;

            // Move relative to the direction the player is facing.
            Vector3 move = transform.right * x + transform.forward * z;
            controller.Move(move * speed * Time.deltaTime);

            if (Input.GetButton("Jump") && grounded)
            {
                velocity.y += Mathf.Sqrt(jumpHeight * -3f * gravity);
            }

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
