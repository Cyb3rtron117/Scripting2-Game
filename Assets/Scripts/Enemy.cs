using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private GameObject _loot;
    [SerializeField] private float _health = 100f;
    [SerializeField] private int _damage = 10;
    public Animator anim;

    [SerializeField] private bool dead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(_health <= 0f && !dead)
        {
            
            //Die();
        }
    }

    public void TakeDamage(int amount)
    {
        _health -= amount;
        anim.SetTrigger("Damaged");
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

            gameObject.SetActive(false); //sets itself inactive
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerManager>().TakeDamage(_damage);
        }
    }

    void CheckHealth()
    {
        if (_health <= 0f && !dead)
        {
            Die();
        }
    }
}
