using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public List <GameObject> enemies = new List<GameObject> ();
    public float timer = 0f;
    public float spawnTime = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (enemies.Count > 0) //only if theres enemies to spawn
        {
            if (timer < spawnTime)
            {
                timer += Time.fixedDeltaTime;
            }
            else
            {
                timer = 0f;
                
                enemies[0].transform.position = gameObject.transform.position; //sets enemy transform to the spawner position
                enemies[0].SetActive(true); //sctivates enemy
                enemies[0].GetComponent<Enemy>().Spawn(); //resets health
                enemies.RemoveAt(0); //removes enemy from list, thus moving next enemy into first slot
            }
        }
        else
        {
            timer = 0f; //resets the 10s cooldown
        }
    }
}
