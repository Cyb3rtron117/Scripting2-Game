using UnityEngine;

public class Spikes : MonoBehaviour
{
    public int SpikeDamageAmount = 10;
    public Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision) //you get it
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerManager>().TakeDamage(SpikeDamageAmount);
            anim.SetTrigger("Spike");
        }
    }
}
