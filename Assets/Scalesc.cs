using System.Collections;
using UnityEngine;

public class Scalesc : MonoBehaviour
{
    public float scaleSpeed = 5.0f; 
    public float minHeight = 0.5f; 
    public float maxHeight = 2.0f;

    private Vector3 targetScale; 

    void Start()
    {
        targetScale = transform.localScale;
    }

    void Update()
    {
        // Check for spacebar input
        if (Input.GetKey(KeyCode.Space))
        {
            targetScale.y = maxHeight;
        }
        else
        {
            targetScale.y = minHeight;
        }
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * scaleSpeed);
    }
}
