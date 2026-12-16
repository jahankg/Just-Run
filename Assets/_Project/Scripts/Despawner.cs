using UnityEngine;

namespace JustRun
{
    public class Despawner : MonoBehaviour
    {
        //Instantiating too many objects in your scene especially bullets or other objects might slow down the framerate.
        //This script is to despawn objects after a short period of time. 
        //DO NOT despawn things that are being referenced in the scene constantly. 

        public float timeTillDespawn;

        void Update()
        {
            timeTillDespawn -= Time.deltaTime;

            if (timeTillDespawn<=0)
            {
                Destroy(this.gameObject);
            }
        
        }
    }
}
