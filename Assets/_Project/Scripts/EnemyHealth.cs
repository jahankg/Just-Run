using UnityEngine;

namespace JustRun
{
    /// <summary>Loses one health point for every collision with an object tagged "bullet".</summary>
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private int health = 3;

        private void OnCollisionEnter(Collision collision)
        {
            if (!collision.gameObject.CompareTag("bullet"))
            {
                return;
            }

            health--;

            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
