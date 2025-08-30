using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class enemymove : MonoBehaviour
{
    private Rigidbody2D rb2D;
    public float speed = 1f;
    public GameObject Destiny;
    public GameObject This;
    private void OnCollisionEnter2D(Collision2D playercollision)
    {
        if (playercollision.collider.tag == "Player")
        {
            Destroy(This);
        }
            }
     void Start()
    {
        rb2D = this.GetComponent<Rigidbody2D>();
       // rb2D.velocity = new Vector2(Destiny.transform.localPosition.x * speed, Destiny.transform.localPosition.y*speed);
    }

    // Update is called once per frame

}
