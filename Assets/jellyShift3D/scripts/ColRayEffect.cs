using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class JellyCollisionRay : MonoBehaviour
{
    LineRenderer lr;
    public float rayLength = 3f;

    void Start()
    {
        lr = GetComponent<LineRenderer>();
        lr.enabled = false;
        lr.positionCount = 2;
    }

    void Update()
    {
        if (lr.enabled)
        {
            lr.SetPosition(0, transform.position);

            // ray behind cube
            lr.SetPosition(1, transform.position + Vector3.back * rayLength);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            lr.enabled = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            lr.enabled = false;
        }
    }
}