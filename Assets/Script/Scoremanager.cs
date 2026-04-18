using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scoremanager : MonoBehaviour
{
    public static Scoremanager instance;

    public int score = 0;
 

    public TextMeshProUGUI scoretext;

private void Awake()
    {
        instance = this;
    }

    public void AddScore(int value)
    {
        score += value;
        scoretext.text = "Score: " + score;
    }
}

