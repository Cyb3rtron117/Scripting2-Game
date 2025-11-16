using System.Linq;
using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    public AudioSource[] audioSources = new AudioSource[4];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PlaySound1()
    {
        audioSources[0].Play();
    }
    public void PlaySound2()
    {
        audioSources[1].Play();
    }
    public void PlaySound3()
    {
        audioSources[2].Play();
    }
    public void PlaySound4()
    {
        audioSources[3].Play();
    }
}
