using UnityEngine;
using UnityEngine.AI;

namespace JustRun
{
    /// <summary>
    /// Sends a <see cref="NavMeshAgent"/> after the player. If no target is assigned,
    /// the GameObject tagged "Player" is used.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyChase : MonoBehaviour
    {
        [SerializeField] private Transform player;

        private NavMeshAgent agent;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            if (player == null)
            {
                GameObject found = GameObject.FindGameObjectWithTag("Player");
                if (found != null)
                {
                    player = found.transform;
                }
            }
        }

        private void Update()
        {
            if (player != null)
            {
                agent.SetDestination(player.position);
            }
        }
    }
}
