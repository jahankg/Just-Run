using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Physics_Levitate : MonoBehaviour
{

    public float intensity;//the intensity of the force
    public float dist;//length of raycast
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    private void FixedUpdate()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position + (Vector3.up*3), Vector3.down, out hit, dist))
        {
            gameObject.GetComponent<Rigidbody>().AddForce(Vector3.up * intensity, ForceMode.Impulse);
            Debug.DrawRay(transform.position, Vector3.down * 5, Color.yellow,5);
            //Debug.Log("Did Hit");
        }
    }
}
