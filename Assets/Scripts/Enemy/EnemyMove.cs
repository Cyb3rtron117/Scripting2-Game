using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMove : MonoBehaviour
{
    public GameObject Player;
    public Transform[] patrolPoints;
    private int currentIndex = 0;
    private NavMeshAgent agent;
    public Animator anim;
    public bool targetPlayer = false;
    public bool run = false;

    public AudioSource walkSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.Find("Player");
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false; //stop rotation for 2d, otherwise may rotate plane and seem invisable
        agent.updateUpAxis = false;

        

        Transform target = FindClosestObject();
        //print(target);
        
        for(int i = 0; i < patrolPoints.Length; i++)
        {
            if (patrolPoints[i] == target)
            {
                currentIndex = i;
            }
        }
        agent.SetDestination(patrolPoints[currentIndex].position);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(!targetPlayer) //only if not targeting the player
        {
            if (!run) //for animals. should be false for everything besides animals
            {
                if (!agent.pathPending && agent.remainingDistance < 0.1f) //if agent is at their target position, move on to the next point
                {
                    currentIndex = (currentIndex + 1) % patrolPoints.Length; //basically a faster way of continuously going up the list of positions
                    agent.SetDestination(patrolPoints[currentIndex].position); //instead of if statements to check what position to go next, it uses the remainder :D
                }
            }
            else
            {
                Vector3 playerDir = (Player.transform.position - transform.position).normalized; //gets the direction the player is in and inverts it
                Vector3 oppositeDir = -playerDir;
                
                agent.SetDestination(oppositeDir + transform.position); //new position is that direction + its position. Next step
            }
        }
        else
        {
            agent.SetDestination(Player.transform.position);
        }

        if (agent.velocity != Vector3.zero)
        {
            anim.SetBool("isWalking", true);
            if (agent.velocity.x > 0) //right
            {
                transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            }
            else if (agent.velocity.x < 0) //left
            {
                transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            }
            if (!walkSound.isPlaying)
            {
                walkSound.Play();
            }
        }
        else
        {
            anim.SetBool("isWalking", false);
            walkSound.Stop();
        }
    }
    public void RunAway(bool should)
    {
        if(should)
        {
            run = true;
        }
        else
        {
            run = false;
            Transform target = FindClosestObject();
            //print(target);
            for (int i = 0; i < patrolPoints.Length; i++)
            {
                if (patrolPoints[i] == target)
                {
                    currentIndex = i;
                }
            }
            agent.SetDestination(patrolPoints[currentIndex].position);
        }
    }

    public void TargetPlayer(bool should)
    {
        targetPlayer = should;
        if(targetPlayer)
        {
            agent.SetDestination(Player.transform.position); //if player is close enough, target them
        }
        else //otherwise go back to patrol
        {
            Transform target = FindClosestObject();
            //print(target);
            for (int i = 0; i < patrolPoints.Length; i++)
            {
                if (patrolPoints[i] == target)
                {
                    currentIndex = i;
                }
            }
            agent.SetDestination(patrolPoints[currentIndex].position);
        }
    }

    Transform FindClosestObject()
    {
        Transform closest = null;
        float minDistance = Mathf.Infinity; //idk exactly why its infinity
        Vector2 currentPosition = transform.position; // current transform. The reference point

        foreach (Transform obj in patrolPoints) //goes through all the patrol points
        {
            Vector2 directionToTarget = (Vector2)obj.transform.position - currentPosition; //uses all the positions in the patrol array minus current transform
            float distanceSqr = directionToTarget.sqrMagnitude; //apparently better to use square magnitude rather than just distance

            if (distanceSqr < minDistance) //sets the closest object to the minimum distance and calculates the next comparison from there. Shortest one gets left over
            {
                minDistance = distanceSqr;
                closest = obj;
            }
        }
        return closest;
    }
}
