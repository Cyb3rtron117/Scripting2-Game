using UnityEngine;

public class Particles : MonoBehaviour
{
    public ParticleSystem _particlesystem;

    public Material _heartMat;
    public Material _starMat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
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

    public void SwapMats(int number)
    {
        if(number == 1)
        {
            _particlesystem.GetComponent<ParticleSystemRenderer>().material = _heartMat;
        }
        if (number == 2)
        {
            _particlesystem.GetComponent<ParticleSystemRenderer>().material = _starMat;
        }
    }
}
