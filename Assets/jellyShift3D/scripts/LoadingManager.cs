using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LoadingManager : MonoBehaviour
{
    public Animator loadinganimation;
    public float loadingtime;
    private bool started;
    private void Start()
    {
        started = false;
        StartCoroutine(loadingcoroutine());
    }
    private void Update()
    {
        if (!started && (Input.anyKeyDown || Input.GetMouseButtonDown(0)))
        {
         Debug.Log("any key pressed");
            started = true;
            StartCoroutine(loadingcoroutine());
        }
    }
    IEnumerator loadingcoroutine()
    {
        loadinganimation.SetFloat("Speed", (1 / loadingtime));
        yield return new WaitForSeconds(loadingtime);
        SceneManager.LoadScene(1);
    }

}
