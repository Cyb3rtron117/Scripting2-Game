using UnityEngine;

public class Weapons : MonoBehaviour
{

    [SerializeField] private bool forPlayer = false; //to toggle in inspector, to determine wether or not to hit the player
    public WeaponType type;

    public BoxCollider2D[] weaponHitboxes = new BoxCollider2D [3];
    public BoxCollider2D hitbox;

    public int weaponDamage;
    public bool hasSwung = false;
    public GameObject body;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var box in weaponHitboxes)
        {
            box.enabled = false;
        }
        SwapBox();
    }

    public void SwapBox()
    {
        
        switch (type)
        {
            case WeaponType.hand:
                weaponDamage = 5;
                hitbox = weaponHitboxes[0]; //smallest hitbox
                body.GetComponent<Animator>().SetBool("emptyHand", true);
                break;
            case WeaponType.smallStone:
                weaponDamage = 10;
                hitbox = weaponHitboxes[1]; //medium hitbox
                body.GetComponent<Animator>().SetBool("emptyHand", false);
                break;
            case WeaponType.mediumStone:
                weaponDamage = 15;
                hitbox = weaponHitboxes[2];
                body.GetComponent<Animator>().SetBool("emptyHand", false);
                break;
            case WeaponType.gold1:
                weaponDamage = 20;
                hitbox = weaponHitboxes[2];
                body.GetComponent<Animator>().SetBool("emptyHand", false);
                break;
            case WeaponType.axe2:
                weaponDamage = 30;
                hitbox = weaponHitboxes[2]; //large hitbox
                body.GetComponent<Animator>().SetBool("emptyHand", false);
                break;
            case WeaponType.mace1:
                weaponDamage = 15;
                hitbox = weaponHitboxes[2];
                body.GetComponent<Animator>().SetBool("emptyHand", false);
                break;
            case WeaponType.mace2:
                weaponDamage = 30;
                hitbox = weaponHitboxes[2];
                body.GetComponent<Animator>().SetBool("emptyHand", false);
                break;
            case WeaponType.axe1:
                weaponDamage = 20;
                hitbox = weaponHitboxes[2]; //large hitbox
                body.GetComponent<Animator>().SetBool("emptyHand", false);
                break;
            case WeaponType.gold2:
                weaponDamage = 30;
                hitbox = weaponHitboxes[2]; //large hitbox
                body.GetComponent<Animator>().SetBool("emptyHand", false);
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!forPlayer && collision.gameObject.CompareTag("Player") && !hasSwung)
        {
            hasSwung = true;
            collision.gameObject.GetComponent<PlayerManager>().TakeDamage(weaponDamage);
        }

        if (forPlayer && collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<Enemy>().TakeDamage(weaponDamage);
        }
    }

    public void EnableHitbox()
    {
        hitbox.enabled = true;
    }
    public void DisableHitbox()
    {
        hitbox.enabled = false;
    }
}

public enum WeaponType
{
    hand,
    smallStone,
    mediumStone,
    gold1,
    axe2,
    mace1,
    mace2,
    axe1,
    gold2,

}
