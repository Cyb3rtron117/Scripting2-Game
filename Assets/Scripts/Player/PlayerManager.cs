using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    private PlayerInputSystem playerInputSys; //input system reference

    public Rigidbody2D rb;
    public float moveSpeed = 1f;
    public float walkspeed = 1f;
    public float sprintSpeed = 1f;
    public float backwardsModifier = 0.25f;


    public bool isSprinting = false;
    public bool isInteracting = false;
    bool InvOpen = false;
    public bool nearCrafter = false;
    public GameObject craftInteract; //interaction text

    public GameObject CraftingUI; //all the UI's
    public GameObject NormalUI;
    public GameObject InventoryUI;
    public GameObject Canvas; //for scene loader
    public Crafting crafting;

    public Image healthBar;
    public const int maxHealth = 100;
    public static float playerHealth;
    [SerializeField] private float _playerHealth;

    public Image shieldBar;
    public float armourReduction = 0f;

    public Animator anim;    

    public Particles _particles;

    [Header("Sounds")]
    public AudioSource hurtSound;
    public AudioSource bite;
    public AudioSource swordSlash;
    public AudioSource walkingSound;
    
    bool dead = false;

    void Awake()
    {
        playerInputSys = new PlayerInputSystem(); //initialising the input system

    }
    void OnEnable()
    {
        playerInputSys.Enable(); //needed for the input system
    }
    void OnDisable()
    {
        playerInputSys.Disable(); //needed for the input system
    }
    void Start()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>(); //gets the rigidbody of the player if there isnt one already assigned
        }
        if (crafting == null)
        {
            crafting = CraftingUI.GetComponent<Crafting>();
        }
        _playerHealth = playerHealth; //to see health in inspector

        NormalUI.SetActive(true); //sets only the normal UI to active, even hiding the interaction prompt
        InventoryUI.SetActive(false);
        CraftingUI.SetActive(false);
        //craftInteract.SetActive(false);

        moveSpeed = walkspeed; //self explanitory
        playerHealth = maxHealth;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        shieldBar.fillAmount = armourReduction;
        healthBar.fillAmount = (playerHealth / maxHealth); //displays a healthbar
        _playerHealth = playerHealth; //to see health in inspector
        if (playerHealth <=0)
        {
            if (!dead)
            {
                dead = true;
                Canvas.GetComponent<SceneLoad>().loadEnd(); //if the player "dies", send them to the end level
            }
        }

        Vector2 playerInput = playerInputSys.Player.Move.ReadValue<Vector2>(); //reads the player's input from the input system and turns it into a vector2

        rb.linearVelocity = playerInput * moveSpeed * (1-backwardsModifier); //sets the player's movement speed by using the Vector 2 variable.backwards modifier used later

        if (playerInput != Vector2.zero)
        {
            anim.SetBool("isWalking", true);
            if (playerInput.x < 0)
            {
                //transform.rotation = Quaternion.Euler(0f, 180f, 0f); //rotates the player left or right based on input
            }
            else if (playerInput.x > 0)
            {
                //transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            }
            if(!walkingSound.isPlaying)
            {
                walkingSound.Play();
            }
            

            //rotate using mouse as reference
            Vector3 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if ((transform.position.x - worldPoint.x) < 0)
            {
                //print("cursor is right");
                transform.rotation = Quaternion.Euler(0f, 0f, 0f);

                if (playerInput.x < 0) //if looking right and going left, apply a 25% decrease in speed. otherwise, dont
                {
                    backwardsModifier = 0.25f;
                }
                else if (playerInput.x > 0)
                {
                    backwardsModifier = 0f;
                }
            }
            else if ((transform.position.x - worldPoint.x) > 0)
            {
                //print("cursor is left");
                transform.rotation = Quaternion.Euler(0f, 180f, 0f);

                if (playerInput.x < 0)  //if looking left and going right, apply a 25% decrease in speed. otherwise, dont
                {
                    backwardsModifier = 0f;
                }
                else if (playerInput.x > 0)
                {
                    backwardsModifier = 0.25f;
                }
            }
        }
        else
        {
            anim.SetBool("isWalking", false);
            walkingSound.Stop();
        }

        

        /*if(playerInputSys.Player.Interact.WasPressedThisFrame())
        {
            isInteracting=true;
        }
        else
        {
            isInteracting = false;
        }*/

        if (playerInputSys.Player.Sprint.IsPressed())
        {
            isSprinting = true;
            moveSpeed = sprintSpeed;
        }
        else
        {
            isSprinting = false;
            moveSpeed = walkspeed;
        }
    }

    

    public void OnOpenInventory() //Shows the Inventory UI. Activates a toggle in doing so.
    {
        print("Opening inventory");
        InvOpen = !InvOpen;
        InventoryUI.SetActive(InvOpen);
    }

    public void OnInteract() 
    {
        isInteracting = !isInteracting; //If the player has interacted, it switches off. If not, it activates
        print("isInteracting");
        if (nearCrafter && isInteracting) //self explanatory. It activates the necessary UI's, like the crafting and inventory and deactivates normal ones
        {
            //NormalUI.SetActive(false);
            
            CraftingUI.SetActive(true);
            InventoryUI.SetActive(true);
            InvOpen = true;
            craftInteract.SetActive(false);
        }
        else
        {
            ExitCrafter(); //if the player is not near the crafter, it will run this, or if the player is no longer interacting with the crafter
        }
    }
    void ExitCrafter() //when the player leaves the crafter, it deactivates and reactivates all necessary UI's
    {
        //NormalUI.SetActive(true);
        
        CraftingUI.SetActive(false);
        InventoryUI.SetActive(false);
        InvOpen = false;
        isInteracting = false;

        crafting.ClearCrafter();//clears the crafting row
    }

    private void OnTriggerEnter2D(Collider2D collision) //when the player enters an area around the crafter, it activated the interaction prompt, and sets the bool to true
    {
        if (collision.gameObject.CompareTag("Crafter"))
        {
            nearCrafter = true;
            craftInteract = collision.transform.GetChild(0).gameObject;
            craftInteract.SetActive(true);
        }
        if (collision.gameObject.CompareTag("Item"))
        {
            collision.gameObject.GetComponent<Item>().PickupItem();
        }
        if (collision.gameObject.CompareTag("DevItem"))
        {
            collision.gameObject.GetComponent<DevItem>().PickupItem();
        }

    }
    private void OnTriggerExit2D(Collider2D collision) //when the player leaves the crafter, it deactivates and reactivates all necessary UI's
    {
        if (collision.gameObject.CompareTag("Crafter"))
        {
            nearCrafter = false;
            craftInteract.SetActive(false);
            ExitCrafter();
        }
    }
    public void TakeDamage(int amount) //method for player to take damage. currently only from crafting
    {
        playerHealth -= (amount * (1-armourReduction));
        anim.SetTrigger("Damaged");
        hurtSound.pitch = Random.Range(0.8f, 1.1f);
        hurtSound.Play();
        //print("Damage taken: " + amount);
    }
    public void Heal(int amount)
    {
        playerHealth += amount;
        bite.pitch = Random.Range(0.8f, 1.1f);
        bite.Play();

    }

    public void OnAttack()
    {
        if (!CraftingUI.activeSelf)
        {
            anim.SetTrigger("Attack");
        }
    }
}