using System.Collections;
using UnityEngine;

public class Scalescd : MonoBehaviour
{
    public float scaleSpeed = 5.0f; 
    public float minHeight = 0.2f; 
   // public float maxHeight = 3.0f;

    private Vector3 targetScale;
    private Vector3 originalScale;

    void Start()
    {
        targetScale = transform.localScale;
        originalScale = targetScale;
    }

    void Update()
    {
        // Check for spacebar input
        if (Input.GetKey(KeyCode.UpArrow))
        {
            targetScale.x = originalScale.x * minHeight;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            targetScale.y = originalScale.y * minHeight;
        }
        else
        {
            targetScale = originalScale;
        }
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * scaleSpeed);
    }
}
