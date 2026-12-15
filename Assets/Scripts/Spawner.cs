using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject objectsToSpawn;
    float timeToNextSpawn; // Tracks How Long We Should Wait Till Next Spaw
    float timeSinceLastSpawn = 0.0f; // Tracks The Time Something Was Last Spawned

    public float minSpawnTime = 0.5f; // Minimum Amount Of Time Between Spawning Objects
    public float maxSpawnTime = 3.0f; // Maximum Amount Of Time Between Spawning Objects
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeToNextSpawn = Random.Range(minSpawnTime, maxSpawnTime);
        Creator();
    }

    public void Creator()
    {
        timeSinceLastSpawn = timeSinceLastSpawn + Time.deltaTime;

        if (timeSinceLastSpawn > timeToNextSpawn)
        {
            Instantiate(objectsToSpawn, GameObject.Find("D1").transform.position, Quaternion.identity); // Clones Item And Spawns It At "D1"
            timeToNextSpawn = Random.Range(minSpawnTime, maxSpawnTime);
            timeSinceLastSpawn = 0.0f;
        }
        
    }
   
}
