using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RayCast_Forward : MonoBehaviour
{
    // Start is called before the first frame update
    public float dist;
    public float intensity;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        RaycastHit hit2;

        if (Physics.Raycast(transform.position , transform.forward * dist, out hit2, 8))
        {
            //hit2.rigidbody.GetComponent<GameObject>();
            if (Input.GetMouseButton(0))
            {
                if (hit2.collider.gameObject.CompareTag("button"))
                {
                    hit2.collider.gameObject.SendMessage("LiftDoor");
                }
                if(hit2.rigidbody != null)
                {
                    hit2.rigidbody.AddForce(transform.forward * intensity, ForceMode.Impulse);

                }
            }
            //gameObject.GetComponent<Rigidbody>().AddForce(Vector3.up * intensity, ForceMode.Impulse);
            Debug.DrawRay(transform.position, transform.forward * 5, Color.yellow, 5);
            //Debug.Log("Did Hit");
        }
    }
}
