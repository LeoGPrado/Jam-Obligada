using UnityEngine;

public class ExitHouse : MonoBehaviour
{
    [SerializeField] private float minDistance;
    [SerializeField] private Transform exitPos;
    private bool inRange;

    private GameObject player;
    private Transform playerPos;
    private void Start()
    {
    }
    private void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
        if(player != null)
        {
            playerPos = player.GetComponent<Transform>();
            CheckDistance();
        }
        TryEnterHouse();
    }

    private void CheckDistance()
    {
        float distance = Vector2.Distance(transform.position, player.transform.position);

        if (distance <= minDistance)
        {
            inRange = true;
        }
        else
        {
            inRange = false;
        }
    }

    private void TryEnterHouse()
    {
        if (inRange)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                MovePlayerInside();
            }
        }
    }

    private void MovePlayerInside()
    {
        playerPos.position = exitPos.position;
    }
}
