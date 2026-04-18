using UnityEngine;

public class LevelReset : MonoBehaviour
{
    public Transform player;
    public Transform playerStartPoint;
    public Transform environment;
    public float resetZ = 0.3f;

    private Vector3 environmentStartPos;

    void Start()
    {
        environmentStartPos = environment.position;
    }

    void Update()
    {
        Debug.Log("player position is " + player.position);
        if (player.position.z >= resetZ)   
        {

            ;            ResetLevel();
        }
    }

    void ResetLevel()
    {
        // reset player
        player.position = playerStartPoint.position;

        // reset environment
        environment.position = environmentStartPos;

        // reactivate all coins/obstacles
        foreach (Transform child in environment)
        {
            child.gameObject.SetActive(true);
        }
    }
}