using UnityEngine;

public class CubeSettinggg : MonoBehaviour
{
    public float rotationSpeed = 1f;
    public float scaleSpeed = 0.5f;
    Vector3 targetScale;
    float localScale;
    Vector3 originalScale;
    float maxScale = 6f;
    bool isGameStarted = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            isGameStarted = true;
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            isGameStarted = false;
        }
        if (isGameStarted)
        {
            float horizontalInput = Input.GetAxis("Horizontal");
            float verticalInput = Input.GetAxis("Vertical");
            transform.Rotate(Vector3.right * verticalInput * rotationSpeed * Time.deltaTime);
            transform.Rotate(Vector3.up * horizontalInput * rotationSpeed * Time.deltaTime);
            if (Input.GetKey(KeyCode.Space))
            {
                targetScale = originalScale * maxScale;
            }
            else if (Input.GetKeyUp(KeyCode.Space))
            {
                targetScale = originalScale;
            }
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, scaleSpeed * Time.deltaTime);
        }
    }
}
