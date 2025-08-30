using UnityEngine;
using System.Collections;

public class cameramovement : MonoBehaviour
{

    public Transform player;
    public Vector3 offset;      

    
    void Start()
    {
    }

    void LateUpdate()
    {

        transform.position = player.position + offset;
       

    }
}