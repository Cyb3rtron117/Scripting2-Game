using UnityEngine;

public class TargetArea : MonoBehaviour
{
    public EnemyMove _enemyMove;
    public Enemy _enemy;
    public triggerType _triggerType;
    void Awake()
    {
        _enemyMove = transform.parent.GetComponent<EnemyMove>();
        _enemy = transform.parent.GetComponent<Enemy>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //print(transform.parent.name);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            if (_triggerType.Equals(triggerType.start)) //for the smaller radius
            {
                _enemyMove.TargetPlayer(true);
            }

            if (_triggerType.Equals(triggerType.animal)) //for triggering animals to run
            {
                _enemyMove.RunAway(true);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (_triggerType.Equals(triggerType.attack)) //for triggering the attack
            {
                _enemy.attacking = true;
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Player"))
        {
            if (_triggerType.Equals(triggerType.exit)) //for the bigger radius
            {
                _enemyMove.TargetPlayer(false);
            }

            if (_triggerType.Equals(triggerType.attack)) //for triggering the attack
            {
                _enemy.attacking = false;
            }

            if (_triggerType.Equals(triggerType.animal)) //for triggering animals to run
            {
                _enemyMove.RunAway(false);
            }
        }
    }
}
public enum triggerType
{
    start,
    exit,
    attack,
    animal,

}
