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
    public List<string> bowRecipe = new List<string> { "stick", "stick", "string" };
    public List<string> swordRecipe = new List<string> { "rock", "rock", "stick" };
    public List<string> arrowRecipe = new List<string> { "rock", "stick", "feather"};

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void craftBow()
    {
        if (!IsCrafting) //prevents spam clicking. only if player is not already busy crafting will it work
        {
            IsCrafting = true; //locks crafting for any new reruns of this methods
            if (bowRecipe.All(item => Inventory.PlayerInventory.Contains(item))) //if the player's inventory has everything inside this list, do this:
            {
                Debug.Log("Inventory has all required items.");
                Player.GetComponent<Inventory>().AddItem("bow"); //add this item to the player's inventory
                foreach (var item in bowRecipe) //remove all the ingredients from the inventory
                {
                    Player.GetComponent<Inventory>().RemoveItem(item);
                }
                PlayerManager.TakeDamage(10); //damage the player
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
                PlayerManager.TakeDamage(10);
            }
            else
            {
                Debug.Log("Inventory doesnt have all required items.");
            }
            IsCrafting = false;
        }

    }

    public void craftArrow()
    {
        if (!IsCrafting)
        {
            IsCrafting = true;
            if (arrowRecipe.All(item => Inventory.PlayerInventory.Contains(item)))
            {
                Debug.Log("Inventory has all required items.");
                Player.GetComponent<Inventory>().AddItem("arrow");
                foreach (var item in arrowRecipe)
                {
                    Player.GetComponent<Inventory>().RemoveItem(item);
                }
                PlayerManager.TakeDamage(10);
            }
            else
            {
                Debug.Log("Inventory doesnt have all required items.");
            }
            IsCrafting = false;
        }

    }

}
