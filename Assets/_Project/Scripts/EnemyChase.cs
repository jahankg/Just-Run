using UnityEngine;
using UnityEngine.AI;

namespace JustRun
{
    public class EnemyChase : MonoBehaviour
    {

        public Transform player;

        void Update()
        {
            GetComponent<NavMeshAgent>().destination = player.position;
        }
    }
}
