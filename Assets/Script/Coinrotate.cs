using UnityEngine;
using UnityEngine.SceneManagement;

public class Coinrotate : MonoBehaviour
{ 
    void Update()
    {
        transform.Rotate(0f, 100 * Time.deltaTime, 0f, Space.World);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Scoremanager.instance.AddScore(1);
            Coinsoundmanager.instance.PlayCoin();
            Destroy(this.gameObject);
        }
    }
}



