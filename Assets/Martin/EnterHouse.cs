using UnityEngine;

public class EnterHouse : MonoBehaviour
{
    [SerializeField] private float minDistance;
    [SerializeField] private Transform enterPos;
    private bool inRange;
    public bool canEnterHouse = true;
    public bool isFake = false;

    private GameObject player;
    private Transform playerPos;
    private PlayerLife playerLife;
    private void Start()
    {
        playerLife = GameObject.FindAnyObjectByType<PlayerLife>();
    }
    private void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
        if (player != null)
        {
            playerPos = player.GetComponent<Transform>();
            CheckDistance();
        }
        TryEnterHouse();
    }

    private void CheckDistance()
    {
        float distance = Vector2.Distance(transform.position, playerPos.position);

        if(distance <= minDistance)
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
        if (inRange && canEnterHouse)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (!isFake)
                {
                    MovePlayerInside();
                }
                else
                {
                    playerLife.OnFail();
                }
            }
        }
    }

    private void MovePlayerInside()
    {
        playerPos.position = enterPos.position;
    }
}
