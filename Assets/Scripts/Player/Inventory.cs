using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{

    public static List <string> PlayerInventory = new List <string> (); //player's inventory. Accessable from almost everywhere
    [SerializeField] private List <string> _playerInv = new List <string> (); //list to view in inspector
    //public List <string> AllItems = new List <string> ();
    public List<GameObject> ItemIcons = new List<GameObject>(); //list of icons that will appear in the inventory

    [Header("Item Removal Test")] //debugging / testing
    public bool test = false;
    public string testItem;
    public int _itemCount;


    int itemCount = 0;

    public GameObject OnscreenIconLocation;
    public GameObject OffscreenIconLocation;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerInventory.Clear (); //clears the inventory at the start. definitely needed
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (test) //debugging / testing
        {
            test = false;            
            for(int i = 0; i<_itemCount; i++)
            {
                RemoveItem(testItem);
            }
        }

        _playerInv = PlayerInventory; //setting it so i can double check the inventory in inspector, since static cant be viewed in it
    }

    public void AddItem(string name) //method to add an item to the list
    {
        PlayerInventory.Add (name);
        int _itemcount = CountItems(name);
        ShowOrHideItem(name, _itemcount);

        PlayerInventory.Sort();
    }
    public void RemoveItem(string name) //method to remove an item to the list
    {
        
        PlayerInventory.Remove(name);
        int _itemcount = CountItems(name);
        ShowOrHideItem(name, _itemcount);
    }

    public int CountItems(string _itemName) //this checks for how many times an item is in the players inventory, and returns that value
    {
        itemCount = 0;

        for(int j =  0; j < PlayerInventory.Count; j++)
        {
            if (PlayerInventory[j] == _itemName)
            {
                itemCount++;
            }
        }
        return itemCount;

    }


    public void ShowOrHideItem(string _name, int counter) //method to upate the visuals of the item in the inventory
    {
        int indexNo = 0;

        for(int k = 0;k<ItemIcons.Count;k++) //searches through the list of icons for the icon with the same name as the item being added/subtracted
        {
            if (ItemIcons[k].name == _name)
            {
                indexNo = k; //gets the index of that icon in that list
            }
        }

        if(counter <= 0) //if the player no longer has that specific item, it hides the icon (from the list of icons) in the inventory
        {
            //ItemIcons[indexNo].SetActive(false);
            ItemIcons[indexNo].transform.SetParent(OffscreenIconLocation.transform, false);

        }
        else
        {
            if (counter == 1) //if the player has one itenm of that name, it will activate the icon for it. If more than one, its already active so no need to do it again
            {
                //ItemIcons[indexNo].SetActive(true);
                ItemIcons[indexNo].transform.SetParent(OnscreenIconLocation.transform, false);
            }

            GameObject _ItemIcon = ItemIcons[indexNo];

            _ItemIcon.GetComponentInChildren<TextMeshProUGUI>().SetText(counter.ToString()); //sets the little number next to the icon to the number of times the player has it (stacking items)
        }
        
    }

    /* Older versions
    
    public static void AddItem(string name, int count)
    {
        for (int i = 0; i < count; i++)
        {
            PlayerInventory.Add(name);
        }
    }
    public static void RemoveItem(string name, int count)
    {
        for(int k = 0; k < count; k++)
        {
            PlayerInventory.Remove(name);
        }
    }*/
}
