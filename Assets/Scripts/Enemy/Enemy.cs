using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private GameObject _loot;
    [SerializeField] private float _health;
    [SerializeField] private int _baseDamage;
    public Animator anim;

    [SerializeField] private bool dead = false;
    [SerializeField] private EnemyType typeOf;

    public bool attacking = false;
    [SerializeField] private float attackCooldown = 1f;
    public float maxCooldown = 1f;
    public Weapons _weapon;
    public AudioSource hurt;
    public AudioSource poof;

    [Header("spawner")]
    public GameObject spawner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Spawn();
    }

    public void Spawn()
    {
        attackCooldown = maxCooldown;
        switch (typeOf)
        {
            case EnemyType.Skeleton:
                _health = 40;
                _baseDamage = 1;
                break;
            case EnemyType.Goblin:
                _health = 40;
                _baseDamage = 1;
                break;
            case EnemyType.StoneGolem:
                _health = 40;
                _baseDamage = 1;
                break;
            case EnemyType.Spider1:
                _health = 20;
                _baseDamage = 1;
                break;
            case EnemyType.Spider2:
                _health = 30;
                _baseDamage = 10;
                break;
            case EnemyType.Animal:
                _health = 10;
                _baseDamage = 0;
                break;
            case EnemyType.Dummy:
                _health = 10;
                _baseDamage = 0;
                break;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(attacking) //if attacking, have a cooldown until next attack
        {
            if(attackCooldown >= maxCooldown)
            {
                _weapon.hasSwung = false;
                anim.SetTrigger("Attack");
                attackCooldown = 0f;
                
            }
            else
            {
                attackCooldown += Time.fixedDeltaTime;
                
            }
            
        }
        else //if not attacking, get ready for the next time
        {
            attackCooldown = maxCooldown;
        }
    }

    public void TakeDamage(int amount)
    {
        _health -= amount;
        anim.SetTrigger("Damaged");
        hurt.pitch = Random.Range(0.8f, 1.2f);
        hurt.Play();
        CheckHealth();
    }
    void Die()
    {
        
        if (!dead)
        {
            if (_loot.transform.parent != null)
            {
                _loot.SetActive(true); //activates the loot item
                _loot.transform.SetParent(null, true); //unparents the loot
            }

            
            //print("dead");
            dead = true;

            if(spawner != null)
            {
                spawner.GetComponent<Spawner>().enemies.Add(gameObject); //add itself to the list of enemies to spawn
            }
            gameObject.SetActive(false); //sets itself inactive
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerManager>().TakeDamage(_baseDamage);
        }
    }

    void CheckHealth()
    {
        if (_health <= 0f && !dead)
        {
            poof.Play();
            Die();
        }
    }
}




public enum EnemyType
{
    Skeleton,
    Goblin,
    StoneGolem,
    Spider1,
    Animal,
    Dummy,
    Spider2,

}