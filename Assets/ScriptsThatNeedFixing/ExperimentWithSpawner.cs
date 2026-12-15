using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperimentWithSpawner : MonoBehaviour
{
    public GameObject objectsToSpawn;
   // [SerializeField] float WaitForSeconds;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Creator();
        
    }

    private void Update()
    {
        
        StartCoroutine(Wait());
    }


    public void Creator()
    {
        Instantiate(objectsToSpawn, GameObject.Find("D1").transform.position, Quaternion.identity); // Clones Item And Spawns It At "D1"     
    }

    IEnumerator Wait()
    {
        Debug.Log("running"); 
        yield return new WaitForSeconds(5); 
        Creator();
        yield return new WaitForSeconds(5);
        Debug.Log("running again");


    }
}

