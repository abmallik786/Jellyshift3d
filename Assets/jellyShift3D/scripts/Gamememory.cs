using UnityEngine;

public class Gamememory : MonoBehaviour
{
    public static Gamememory instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
       //   DontDestroyOnLoad(gameObject);
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
