using NUnit.Framework;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{

    public Transform[] spawners; //list of spawn locations
    public GameObject[] items; //list of prefabs to spawn

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Spawn();
        Spawn();
        Spawn();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Spawn()
    {
        int whichLocation = Random.Range(0, spawners.Length); //randomises the location between all the spawners
        int whichItem = Random.Range(0, items.Length); //randomises which item to spawn

        GameObject spawnItem = items[whichItem];
        Vector2 spawnLocation = spawners[whichLocation].position;

        Instantiate(spawnItem, spawnLocation, Quaternion.identity); //spawns the randomised item at the randomised place

    }
}
