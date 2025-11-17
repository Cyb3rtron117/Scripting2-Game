using UnityEngine;

public class Item : MonoBehaviour
{
    public string itemName; //name of item
    public int amount = 1;
    //public GameObject spawner;

    public GameObject Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //spawner = GameObject.Find("spawner"); //just in case spawner couldnt be dragged into inspector window
        Player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PickupItem()
    {
        //spawner.GetComponent<ItemSpawner>().Spawn(); //call the spawner, add this item to the player's inventory, and deactivate it. Deactivate for now, not delete
        for (int i = 0; i < amount; i++)
        {
            Player.GetComponent<Inventory>().AddItem(itemName);
        }
        //gameObject.SetActive(false);
        Destroy(gameObject);
        
    }
}
