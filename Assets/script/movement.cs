using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
//using System.Security.Cryptography;
using UnityEngine;
public class movement : MonoBehaviour
{

    bool flip = true;
    private float h;
    private float v;
    public float speed = 5;
    [SerializeField]
    private Animator anim;
    [SerializeField]
    private SpriteRenderer sr;
    [SerializeField]
    private Rigidbody2D mybody;
    [SerializeField]
    private string WALK_ANIMATION = "walk";
    void Wake()
    {
        mybody = GetComponent <Rigidbody2D>();
        anim = GetComponent <Animator>();
        sr = GetComponent <SpriteRenderer>();
    }
    // Start is called before the first frame update
        void Start()
    {
       // Wake();
    }

    // Update is called once per frame
    void Update()
    {
        playermove();
        animateplayer();
    }

    void playermove()
    {
        h = Input.GetAxisRaw("Horizontal");
        v = Input.GetAxisRaw("Vertical");
        Vector3 pos = transform.position;
        pos.x += h * speed * Time.deltaTime;
        pos.y += v * speed * Time.deltaTime;
        if (h < 0)
        {
            flip = false;
            flipobj();
        }
        if(h>0)
        {
            flip = true;
            flipobj();
        }
        transform.position = pos;
    }



    void animateplayer()
    {
        if (h > 0 || v > 0||h<0||v<0)
        {
            anim.SetBool(WALK_ANIMATION, true);
        }
        else
        {
            anim.SetBool(WALK_ANIMATION, false);
        }
    }

    void flipobj()
    {
        if (flip == false)
        {
            gameObject.transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            gameObject.transform.localScale = new Vector3(1, 1, 1);
        }
    }




}
