using UnityEngine;

public class Followcamera : MonoBehaviour
{
    public GameObject cameraj;
    public Vector3 offSet = new Vector3(-0.31f,2.25f,-3.4f);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = cameraj.transform.position + offSet;
    }
}
