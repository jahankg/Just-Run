using UnityEngine;

namespace JustRun
{
    /// <summary>
    /// Destroys its GameObject after a delay. Put it on short-lived objects such as
    /// projectiles so they don't pile up and slow the scene down.
    /// </summary>
    public class Despawner : MonoBehaviour
    {
        [SerializeField] private float timeTillDespawn = 5f;

        private void Start()
        {
            Destroy(gameObject, timeTillDespawn);
        }
    }
}
