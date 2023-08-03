using UnityEngine;

namespace JustRun
{
    /// <summary>
    /// First-person camera look. Pitch is applied to this transform (the camera),
    /// yaw to <see cref="playerBody"/>. Escape releases the cursor, a click grabs it again.
    /// </summary>
    public class MouseLook : MonoBehaviour
    {
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private Transform playerBody;

        private float xRotation;

        private void Start()
        {
            if (playerBody == null)
            {
                playerBody = transform.parent;
            }

            if (playerBody == null)
            {
                Debug.LogError("MouseLook needs a player body to rotate. Assign one or parent the camera to the player.", this);
                enabled = false;
                return;
            }

            Cursor.lockState = CursorLockMode.Locked;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = CursorLockMode.None;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    Cursor.lockState = CursorLockMode.Locked;
                }

                return;
            }

            // Mouse axes already report per-frame deltas, so they are not scaled by Time.deltaTime.
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            // Clamp so the player can't look past straight up or straight down.
            xRotation = Mathf.Clamp(xRotation - mouseY, -90f, 90f);

            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            playerBody.Rotate(Vector3.up * mouseX);
        }
    }
}
