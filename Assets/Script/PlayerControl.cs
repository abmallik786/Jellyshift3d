using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish"))
       {
            Debug.Log("You Win");
            Time.timeScale = 0f;
       }  
    }
}
