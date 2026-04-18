using UnityEngine;

public class Bgmusic : MonoBehaviour
{
    public AudioSource audioforbg;
  
    void Start()
    {
        audioforbg.loop = true;
        audioforbg.Play();

    }
    void Update()
    {
        
    }
}
