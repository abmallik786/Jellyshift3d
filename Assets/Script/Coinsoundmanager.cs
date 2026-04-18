using UnityEngine;

public class Coinsoundmanager : MonoBehaviour
{
    public static  Coinsoundmanager instance;

    public AudioSource audioSource;
    public AudioClip coinSound;

    private void Awake()
    {
        instance = this;
    }

    public void PlayCoin()
    {
    audioSource.PlayOneShot(coinSound);
    }
}
