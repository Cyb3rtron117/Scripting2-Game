using UnityEngine;

public class Weapons : MonoBehaviour
{

    [SerializeField] private bool forPlayer = false; //to toggle in inspector, to determine wether or not to hit the player

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!forPlayer && collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerManager>().TakeDamage(10); //THIS VALUE WILL CHANGE WITH WEAPONS IN FUTURE
        }

        if (forPlayer && collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<Enemy>().TakeDamage(10);
        }
    }
}
