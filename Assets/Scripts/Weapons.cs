using UnityEngine;

public class Weapons : MonoBehaviour
{

    [SerializeField] private bool forPlayer = false; //to toggle in inspector, to determine wether or not to hit the player
    public WeaponSize size;
    public WeaponType type;

    public BoxCollider2D[] weaponHitboxes = new BoxCollider2D [3];
    public BoxCollider2D hitbox;

    public int weaponDamage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var box in weaponHitboxes)
        {
            box.enabled = false;
        }
        switch(size)
        {
            case WeaponSize.small:
                hitbox = weaponHitboxes[0];
                break;
            case WeaponSize.medium:
                hitbox = weaponHitboxes[1];
                break;
            case WeaponSize.large:
                hitbox = weaponHitboxes[2];
                break;
        }

        switch(type)
        {
            case WeaponType.hand:
                weaponDamage = 5;
                break;
            case WeaponType.smallStone:
                weaponDamage = 10;
                break;
            case WeaponType.mediumStone:
                weaponDamage = 15;
                break;
            case WeaponType.gold1:
                weaponDamage = 20;
                break;
            case WeaponType.axe:
                weaponDamage = 20;
                break;
            case WeaponType.mace:
                weaponDamage = 20;
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!forPlayer && collision.gameObject.CompareTag("Player"))
        {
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
public enum WeaponSize
{
    small,
    medium,
    large
}

public enum WeaponType
{
    hand,
    smallStone,
    mediumStone,
    gold1,
    axe,
    mace,

}
