using UnityEngine;
using UnityEngine.InputSystem;

public class camAnim : MonoBehaviour
{
    public GameObject Player;
    [SerializeField] bool skipIntro = false;
    [SerializeField] bool tutorial = false;
    Animator anim;


    private void Awake()
    {
        Player = GameObject.Find("Player");
        anim = GetComponent<Animator>();

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim.SetBool("skip", skipIntro);
        anim.SetBool("tutorial", tutorial);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Lock()
    {
        Player.GetComponent<PlayerInput>().enabled = false;
        Player.GetComponent<PlayerManager>().enabled = false;
    }
    public void Unlock()
    {
        Player.GetComponent<PlayerInput>().enabled = true;
        Player.GetComponent<PlayerManager>().enabled = true;
    }
}
