using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Crafting : MonoBehaviour
{
    public GameObject Player;

    public bool IsCrafting = false;
    [Header("Template Recipe")]
    public List<string> templateRecipe = new List<string> { };

    [Header("Example Recipes")] //Recipes. These will change and there will be more
    public List<string> stickRecipe = new List<string> { "wood"};
    public List<string> swordRecipe = new List<string> { "stick", "rock", "string" };
    public List<string> sword2Recipe = new List<string> { "bone", "gold", "gold", "string"};

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void craftStick()
    {
        if (!IsCrafting) //prevents spam clicking. only if player is not already busy crafting will it work
        {
            IsCrafting = true; //locks crafting for any new reruns of this methods
            if (stickRecipe.All(item => Inventory.PlayerInventory.Contains(item))) //if the player's inventory has everything inside this list, do this:
            {
                Debug.Log("Inventory has all required items.");
                Player.GetComponent<Inventory>().AddItem("stick"); //add this item to the player's inventory
                foreach (var item in stickRecipe) //remove all the ingredients from the inventory
                {
                    Player.GetComponent<Inventory>().RemoveItem(item);
                }
                Player.GetComponent<PlayerManager>().TakeDamage(10);
            }
            else
            {
                Debug.Log("Inventory doesnt have all required items."); //if player doesnt have everything, it just does nothing
            }
            IsCrafting=false; //resets crafting, so it works again next frame
        }

    }
    //The rest is going to be exactly the same, so im not gonna explain it
    public void craftSword()
    {
        if (!IsCrafting)
        {
            IsCrafting = true;
            if (swordRecipe.All(item => Inventory.PlayerInventory.Contains(item)))
            {
                Debug.Log("Inventory has all required items.");
                Player.GetComponent<Inventory>().AddItem("sword");
                foreach (var item in swordRecipe)
                {
                    Player.GetComponent<Inventory>().RemoveItem(item);
                }
                Player.GetComponent <PlayerManager>().TakeDamage(10);
            }
            else
            {
                Debug.Log("Inventory doesnt have all required items.");
            }
            IsCrafting = false;
        }

    }

    public void craftSword2()
    {
        if (!IsCrafting)
        {
            IsCrafting = true;
            if (sword2Recipe.All(item => Inventory.PlayerInventory.Contains(item)))
            {
                Debug.Log("Inventory has all required items.");
                Player.GetComponent<Inventory>().AddItem("sword2");
                foreach (var item in sword2Recipe)
                {
                    Player.GetComponent<Inventory>().RemoveItem(item);
                }
                Player.GetComponent<PlayerManager>().TakeDamage(10);
            }
            else
            {
                Debug.Log("Inventory doesnt have all required items.");
            }
            IsCrafting = false;
        }

    }

}
