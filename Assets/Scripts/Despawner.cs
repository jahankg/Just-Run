using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Despawner : MonoBehaviour
{
    // Start is called before the first frame update

    //Instantiating too many objects in your scene especially bullets or other objects might slow down the framerate.
    //This script is to despawn objects after a short period of time. 
    //DO NOT despawn things that are being referencecd in the scene constantly. 

    public float timeTillDespawn;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeTillDespawn -= Time.deltaTime;

        if (timeTillDespawn<=0)
        {
            Destroy(this.gameObject);
        }
        
    }
}
