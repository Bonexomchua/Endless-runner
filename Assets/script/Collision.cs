using UnityEngine.SceneManagement;
using UnityEngine;

public class Collision : MonoBehaviour
{

    private int health = 100;
    public GameObject player;
    private void OnCollisionEnter2D(Collision2D playercollision)
    {
        if (playercollision.collider.tag == "Enemy")
        {
            Debug.Log("You hit an enemy!!");
            health = health - 10;
            Debug.Log(health);
        }
        else
        {
            Debug.Log("You hit something...");
            if (health < 100)
            {
                health += 5;
                Debug.Log(health);
            }

        }
        if (health == 0)
        {
            //Destroy(player);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

    }


}
