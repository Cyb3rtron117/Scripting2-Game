using UnityEngine;
using UnityEngine.UI;

public class InvItem : MonoBehaviour
{
    [Header("Item")]
    [SerializeField] private ItemTypes typeOf;
    public WeaponType _weaponType;
    [SerializeField] private string itemName;
    [Range(0, 1)] public float armourAmount;

    [Header("Player stuff")]
    public GameObject Inventory;
    public GameObject MainhandSlot;
    public GameObject OffhandSlot;
    public GameObject ArmourSlot;
    public GameObject Player;
    public GameObject PlayerBody;
    public Sprite DefaultBody;
    public GameObject playerMainhand;
    public GameObject playerOffhand;
    public GameObject playerWeapon;
    public GameObject playerShield;
    public Animator playerAnim;

    [Header("Particles")]
    public Particles _particles;
    [Header("Sounds")]
    public AudioSource swordEquip;
    public AudioSource equipSound;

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
                _particles.SwapMats(2);
                playerAnim.SetTrigger("Particles");
                if (gameObject.transform.parent == MainhandSlot.transform) //if is in mainhand, go back to inventory
                {
                    print("back");
                    ReturnToInv();

                    swordEquip.pitch = Random.Range(0.8f, 1.2f);
                    swordEquip.Play();
                }
                else
                {
                    if(MainhandSlot.transform.childCount > 0) //if mainhand has a weapon, send it to inventory before putting this item in its place
                    {
                        MainhandSlot.transform.GetChild(0).gameObject.GetComponent<InvItem>().ReturnToInv();
                        gameObject.transform.SetParent(MainhandSlot.transform, false);
                        SwapInMainhand();

                        swordEquip.pitch = Random.Range(0.8f, 1.2f);
                        swordEquip.Play();
                    }
                    else
                    {
                        gameObject.transform.SetParent(MainhandSlot.transform, false); //no item there? put self there
                        SwapInMainhand();

                        swordEquip.pitch = Random.Range(0.8f, 1.2f);
                        swordEquip.Play();
                    }
                }
                break;
            case ItemTypes.heal:
                Player.GetComponent<PlayerManager>().Heal(10);
                _particles.SwapMats(1);
                playerAnim.SetTrigger("Particles");
                Player.GetComponent<Inventory>().RemoveItem(itemName); //item gets used
                break;
            case ItemTypes.ingredient:
                
                break;

            case ItemTypes.armour:
                print(gameObject.transform.parent.name);
                _particles.SwapMats(2);
                playerAnim.SetTrigger("Particles");
                if (gameObject.transform.parent == ArmourSlot.transform) //if in armour slot and clicked, go back to inventory
                {
                    print("back");
                    PlayerBody.GetComponent<SpriteRenderer>().sprite = DefaultBody; //set player image back to default
                    ReturnToInv();

                    equipSound.pitch = Random.Range(0.8f, 1.2f);
                    equipSound.Play();
                }
                else
                {
                    if (ArmourSlot.transform.childCount > 0) //if armour slot has armour, send it to inventory before putting this item in its place
                    {
                        print("swap");
                        ArmourSlot.transform.GetChild(0).gameObject.GetComponent<InvItem>().ReturnToInv();
                        gameObject.transform.SetParent(ArmourSlot.transform, false);
                        Player.GetComponent<PlayerManager>().armourReduction = armourAmount;
                        PlayerBody.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<Image>().sprite; //put this sprite in players body

                        equipSound.pitch = Random.Range(0.8f, 1.2f);
                        equipSound.Play();
                    }
                    else
                    {
                        gameObject.transform.SetParent(ArmourSlot.transform, false); //no item there? put self there
                        Player.GetComponent<PlayerManager>().armourReduction = armourAmount;
                        PlayerBody.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<Image>().sprite; //put this sprite in players body

                        equipSound.pitch = Random.Range(0.8f, 1.2f);
                        equipSound.Play();
                    }
                }
                break;

            case ItemTypes.shield:
                print(gameObject.transform.parent.name);
                _particles.SwapMats(2);
                playerAnim.SetTrigger("Particles");
                if (gameObject.transform.parent == OffhandSlot.transform) //if in offhand slot and clicked, go back to inventory
                {
                    print("back");
                    playerShield.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<Image>().sprite; //put shield in offhand
                    ReturnToInv();

                    equipSound.pitch = Random.Range(0.8f, 1.2f);
                    equipSound.Play();
                }
                else
                {
                    if (OffhandSlot.transform.childCount > 0) //if offhand slot has shield, send it to inventory before putting this item in its place
                    {
                        print("swap");
                        OffhandSlot.transform.GetChild(0).gameObject.GetComponent<InvItem>().ReturnToInv();
                        gameObject.transform.SetParent(OffhandSlot.transform, false);
                        Player.GetComponent<PlayerManager>().shieldReduction = armourAmount;
                        playerShield.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<Image>().sprite; //put shield in offhand

                        equipSound.pitch = Random.Range(0.8f, 1.2f);
                        equipSound.Play();
                    }
                    else
                    {
                        gameObject.transform.SetParent(OffhandSlot.transform, false); //no item there? put self there
                        Player.GetComponent<PlayerManager>().shieldReduction = armourAmount;
                        playerShield.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<Image>().sprite; //put shield in offhand

                        equipSound.pitch = Random.Range(0.8f, 1.2f);
                        equipSound.Play();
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
                gameObject.transform.SetParent(Inventory.transform, false); //returns to inventory
                playerMainhand.GetComponent<Weapons>().type = WeaponType.hand; //sets the playerhand to nothing
                playerWeapon.GetComponent<SpriteRenderer>().sprite = null; //empties the hand
                playerMainhand.GetComponent<Weapons>().SwapBox(); //swaps out the stats for the weapon now in the player's hand

                break;
            case ItemTypes.heal:
                
                break;
            case ItemTypes.ingredient:

                break;
            case ItemTypes.armour:
                gameObject.transform.SetParent(Inventory.transform, false);
                Player.GetComponent<PlayerManager>().armourReduction = 0;
                
                break;
            case ItemTypes.shield:
                gameObject.transform.SetParent(Inventory.transform, false); //returns to inventory
                playerShield.GetComponent<SpriteRenderer>().sprite = null; //empties the offhand


                break;

        }
    }

    void SwapInMainhand()
    {
        playerMainhand.GetComponent<Weapons>().type = _weaponType;
        playerWeapon.GetComponent<SpriteRenderer>().sprite = gameObject.GetComponent<Image>().sprite;
        playerMainhand.GetComponent<Weapons>().SwapBox(); //swaps out the stats for the weapon now in the player's hand
    }


}





public enum ItemTypes
{
    weapon, 
    heal, 
    ingredient,
    armour,
    shield,

}
