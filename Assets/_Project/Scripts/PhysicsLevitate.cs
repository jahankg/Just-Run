using UnityEngine;

namespace JustRun
{
    public class PhysicsLevitate : MonoBehaviour
    {

        public float intensity;//the intensity of the force
        public float dist;//length of raycast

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
}
