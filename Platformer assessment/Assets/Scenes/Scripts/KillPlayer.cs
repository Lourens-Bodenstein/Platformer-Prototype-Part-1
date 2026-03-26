using UnityEngine;
using UnityEngine.SceneManagement;
public class KillPlayer : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    
        {
            // Check if the thing we hit is tagged as "Player"
            if (collision.CompareTag("Player"))
            {
                Invoke("Player_Die", 0.5f);
            }
        }

        void Player_Die()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    
}
