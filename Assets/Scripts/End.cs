using UnityEngine;

public class End : MonoBehaviour
{
    public GameObject canvas;
    public bool realEnd = true; //just for if its the tutorial end or not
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
        if(collision.CompareTag("Player"))
        {
            if (realEnd)
            {
                canvas.GetComponent<SceneLoad>().LoadWin();
            }
            else
            {
                canvas.GetComponent<SceneLoad>().loadLevel();
            }
        }
    }
}
