using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class objectspawner : MonoBehaviour
{
    public GameObject objectspawnerPrefab;
    public float spawntimer = 3f;
    public float spawndelay = 3f;
    private bool live = false;

    private void Start()
    {
        InvokeRepeating("Spawn", spawntimer, spawndelay);
    }




    private void Spawn()
    {
        Vector2 randomPosition = new Vector2(Random.Range(-10,10), Random.Range(-10, 10));
        Instantiate(objectspawnerPrefab, randomPosition, Quaternion.identity);
            if (live)
            {
            CancelInvoke("Spawn");
        }
    }



}
