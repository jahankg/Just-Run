using UnityEngine;

namespace JustRun
{
    /// <summary>
    /// Enemy hit points. Objects tagged "bullet" deal <see cref="bulletDamage"/> on contact;
    /// other sources can call <see cref="TakeDamage"/>.
    /// </summary>
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private int health = 3;
        [SerializeField] private int bulletDamage = 1;

        public void TakeDamage(int amount)
        {
            health -= amount;

            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("bullet"))
            {
                TakeDamage(bulletDamage);
            }
        }
    }
}
