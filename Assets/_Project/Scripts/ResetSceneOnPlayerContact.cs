using UnityEngine;
using UnityEngine.SceneManagement;

namespace JustRun
{
    public class ResetSceneOnPlayerContact : MonoBehaviour
    {

        private void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.name == "Player")
            {
                SceneManager.LoadScene(0);
            }
        }

    }
}
