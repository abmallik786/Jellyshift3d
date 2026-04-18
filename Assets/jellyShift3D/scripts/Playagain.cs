using UnityEngine;
using UnityEngine.SceneManagement;

public class Playagain : MonoBehaviour
{
    private AudioSource audiosource;
    public AudioClip audioclick;
    void Start()
    {
        audiosource = GetComponent<AudioSource>();
    }
    public void Playagainclick()
    {
       
        audiosource.PlayOneShot(audioclick);
        SceneManager.LoadScene(0);
    }




    // Start is called once before the first execution of Update after the MonoBehaviour is created


    // Update is called once per frame
    void Update()
    {
        
    }
}
