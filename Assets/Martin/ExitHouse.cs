using UnityEngine;

public class ExitHouse : MonoBehaviour
{
    [SerializeField] private float minDistance;
    [SerializeField] private Transform exitPos;
    private bool inRange;

    private Transform player;
    private void Start()
    {
    }
    private void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        }
        CheckDistance();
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
        player.position = exitPos.position;
    }
}
