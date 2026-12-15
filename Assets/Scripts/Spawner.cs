using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject objectsToSpawn; // Prefab To Be Spawned
    public GameObject Follow; // Creates A Public That Allows There To Be A Plate Where The Desserts Spawn
    public  float WaitForSeconds;

    void Start()
    {
        StartCoroutine(Wait());
    }

    public void Creator()
    {
      Instantiate(objectsToSpawn, Follow.transform.position, Quaternion.identity); // Clones An Item And Spawns It At The Position Of Follwo
    }
    IEnumerator Wait()
    {
        while (true)
        {
            Creator();
            yield return new WaitForSeconds(60);
        }
    }
}
