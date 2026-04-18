using UnityEngine;

public class Camerafollow : MonoBehaviour
{
  //ublic GameObject cubeplayer;
    public Transform player;
    Vector3 offset; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
        offset = transform.position - player.position;     // -3 on z axis 
    }
    private void LateUpdate()
    {
        transform.position = player.position + offset;
    }
 
}
