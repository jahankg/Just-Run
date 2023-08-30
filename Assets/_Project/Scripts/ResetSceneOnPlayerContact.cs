using UnityEngine;
using UnityEngine.SceneManagement;

namespace JustRun
{
    /// <summary>Reloads the current scene when the player (tag "Player") touches this object.</summary>
    public class ResetSceneOnPlayerContact : MonoBehaviour
    {
        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }
}
