using UnityEngine;

public class Particles : MonoBehaviour
{
    public ParticleSystem _particlesystem;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _particlesystem = GetComponent<ParticleSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Play()
    {
        _particlesystem.Play();
    }
}
