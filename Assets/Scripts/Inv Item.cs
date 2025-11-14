using UnityEngine;

public class InvItem : MonoBehaviour
{
    [SerializeField] private ItemTypes typeOf;
    public GameObject Inventory;
    public GameObject MainhandSlot;
    public GameObject OffhandSlot;
    public GameObject ArmourSlot;
    public GameObject Player;
    public GameObject playerMainhand;
    public GameObject playerOffhand;
    [SerializeField] private string itemName;
    [Range(0, 1)] public float armourAmount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Player == null)
        {
            Player = GameObject.Find("Player");
        }
        itemName = gameObject.name;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DoThing()
    {
        switch (typeOf)
        {
            case ItemTypes.weapon:
                print(gameObject.transform.parent.name);
                if (gameObject.transform.parent == MainhandSlot.transform) //if is in mainhand, go back to inventory
                {
                    print("back");
                    ReturnToInv();
                }
                else
                {
                    if(MainhandSlot.transform.childCount > 0) //if mainhand has a weapon, send it to inventory before putting this item in its place
                    {
                        MainhandSlot.transform.GetChild(0).gameObject.GetComponent<InvItem>().ReturnToInv();
                        gameObject.transform.SetParent(MainhandSlot.transform, false);
                    }
                    else
                    {
                        gameObject.transform.SetParent(MainhandSlot.transform, false); //no item there? put self there
                    }
                }
                break;
            case ItemTypes.heal:
                Player.GetComponent<PlayerManager>().Heal(10);
                Player.GetComponent<Inventory>().RemoveItem(itemName); //item gets used
                break;
            case ItemTypes.ingredient:
                
                break;

            case ItemTypes.armour:
                print(gameObject.transform.parent.name);
                if (gameObject.transform.parent == ArmourSlot.transform) //same as weapon
                {
                    print("back");
                    ReturnToInv();
                }
                else
                {
                    if (ArmourSlot.transform.childCount > 0) //if armour slot has armour, send it to inventory before putting this item in its place
                    {
                        print("swap");
                        ArmourSlot.transform.GetChild(0).gameObject.GetComponent<InvItem>().ReturnToInv();
                        gameObject.transform.SetParent(ArmourSlot.transform, false);
                        Player.GetComponent<PlayerManager>().armourReduction = armourAmount;
                    }
                    else
                    {
                        gameObject.transform.SetParent(ArmourSlot.transform, false); //no item there? put self there
                        Player.GetComponent<PlayerManager>().armourReduction = armourAmount;
                    }
                }
                break;
            
        }
    }

    public void ReturnToInv()
    {
        switch (typeOf)
        {
            case ItemTypes.weapon:
                gameObject.transform.SetParent(Inventory.transform, false);
                
                break;
            case ItemTypes.heal:
                
                break;
            case ItemTypes.ingredient:

                break;
            case ItemTypes.armour:
                gameObject.transform.SetParent(Inventory.transform, false);
                Player.GetComponent<PlayerManager>().armourReduction = armourAmount;
                
                break;

        }
    }


}





public enum ItemTypes
{
    weapon, 
    heal, 
    ingredient,
    armour,

}
