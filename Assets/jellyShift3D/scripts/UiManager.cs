using UnityEngine;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{

    public GameObject finishPanel;

    public void PlayAgain()
    {
        finishPanel.SetActive(false);   // hide panel
        Time.timeScale = 1f;            // resume game
                                        //   SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        SceneManager.LoadScene(0);
    }
}
