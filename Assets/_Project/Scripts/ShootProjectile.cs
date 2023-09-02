using UnityEngine;

namespace JustRun
{
    /// <summary>
    /// Right click launches <see cref="projectilePrefab"/> along this transform's forward vector.
    /// Attach it to the camera so shots go where the player is looking.
    /// </summary>
    public class ShootProjectile : MonoBehaviour
    {
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private float projectileForce = 25f;
        [SerializeField] private float spawnDistance = 2f;
        [SerializeField] private float cooldown = 0.25f;

        private float nextShotTime;

        private void Update()
        {
            if (!Input.GetMouseButtonDown(1) || Time.time < nextShotTime)
            {
                return;
            }

            nextShotTime = Time.time + cooldown;

            // Spawn in front of the camera so the projectile doesn't start inside the player.
            GameObject projectile = Instantiate(
                projectilePrefab,
                transform.position + transform.forward * spawnDistance,
                Quaternion.identity);

            if (projectile.TryGetComponent(out Rigidbody body))
            {
                body.AddForce(transform.forward * projectileForce, ForceMode.Impulse);
            }
        }
    }
}
