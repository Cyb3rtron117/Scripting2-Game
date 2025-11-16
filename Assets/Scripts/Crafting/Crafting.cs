using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Crafting : MonoBehaviour
{
    public GameObject Player;

    public bool IsCrafting = false;
    [Header("Crafter Recipe")]
    public static List<string> CrafterRecipe = new List<string>(1);
    [SerializeField] private List<string> _recipe = new List<string>(1); //to see in inspector

    public static Image[] Items = new Image[4];
    public Image[] _items = new Image[4];

    public static TextMeshProUGUI[] ItemCounts = new TextMeshProUGUI[4];
    public  TextMeshProUGUI[] _itemCounts = new TextMeshProUGUI[4];

    public static Sprite Blank;
    public Sprite _blank;

    public static string ItemAdd;

    public static int damageAmt = 0;
    [Header("sound")]
    public AudioSource craftSound;

    private void Awake()
    {
        Items = _items;
        ItemCounts = _itemCounts;
        Blank = _blank;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ClearCrafter();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        _recipe = CrafterRecipe;
    }
    public void ClearCrafter()
    {
        if(Blank == null)
        {
            Blank = _blank;
        }
        CrafterRecipe = new List<string>(); //clears the recipe list by unlinking it and making a new one
        foreach (var item in Items)
        {
            item.sprite = Blank;
            
        }
        foreach (var item in ItemCounts)
        {
            item.SetText("");
        }
        damageAmt = 0;
    }
    public void craftItem()
    {
        if (CrafterRecipe.Count > 0)
        {
            if (!IsCrafting) //prevents spam clicking. only if player is not already busy crafting will it work
            {
                IsCrafting = true; //locks crafting for any new reruns of this methods

                if (ContainsAllItems()) //if the player's inventory has everything inside this list, do this:
                {
                    Debug.Log("Inventory has all required items.");
                    Player.GetComponent<Inventory>().AddItem(ItemAdd); //add this item to the player's inventory
                    foreach (var item in CrafterRecipe) //remove all the ingredients from the inventory
                    {
                        Player.GetComponent<Inventory>().RemoveItem(item);
                    }
                    Player.GetComponent<PlayerManager>().TakeDamage(damageAmt);
                    craftSound.pitch = UnityEngine.Random.Range(0.8f, 1.2f); //because i use both system and unity engine libraries i have to specify which range im calling
                    craftSound.Play();
                }
                else
                {
                    Debug.Log("Inventory doesnt have all required items."); //if player doesnt have everything, it just does nothing
                }
                IsCrafting = false; //resets crafting, so it works again next frame
            }
        }
        else
        {
            Debug.LogWarning("Crafter Recipe is empty!");
        }

    }


    public bool ContainsAllItems()
    {
        
        var mainListCounts = new Dictionary<string, int>();
        foreach (var item in Inventory.PlayerInventory)
        {
            if (mainListCounts.ContainsKey(item)) //builds up a dictionary from the player inventory list, including the duplicates
            {
                mainListCounts[item]++;
            }
            else
            {
                mainListCounts[item] = 1;
            }
        }

        // Check if the player inventory has the correct amounts of everything in the list. Does the crafting recipe fit into the player's inventory basically
        foreach (var item in CrafterRecipe)
        {
            if (mainListCounts.ContainsKey(item) && mainListCounts[item] > 0)
            {
                mainListCounts[item]--; // use up one instance of the item.
            }
            else
            {
                return false; // Item not found or not enough duplicates.
            }
        }

        return true;
    }

    public static void TakeRecipe(string name, Sprite item1, int count1, Sprite item2, int count2, Sprite item3, int count3, Sprite item4, int count4)
    {
        ItemAdd = name;

        //sprites
        Items[0].sprite = item1;

        if(item2 != null)
        {
            Items[1].sprite = item2;
        }
        else
        {
            Items[1].sprite = Blank;
        }

        if(item3 != null)
        { 
            Items[2].sprite = item3;
        }
        else
        {
            Items[2].sprite = Blank;
        }

        if (item4 != null)
        {
            Items[3].sprite = item4;
        }
        else
        {
            Items[3].sprite = Blank;
        }

        //Item counters
        ItemCounts[0].SetText(count1.ToString());

        if (count2 > 0)
        {
            ItemCounts[1].SetText(count2.ToString());
        }
        else
        {
            ItemCounts[1].SetText("");
        }

        if (count3 > 0)
        {
            ItemCounts[2].SetText(count3.ToString());
        }
        else
        {
            ItemCounts[2].SetText("");
        }

        if (count4 > 0)
        {
            ItemCounts[3].SetText(count4.ToString());
        }
        else
        {
            ItemCounts[3].SetText("");
        }
        
    }
    

}
