using UnityEngine;

public class ZoneTrigger : MonoBehaviour
{
    [SerializeField] private EnterHouse thisEnter;
    [SerializeField] private Transform outHouse;
    [SerializeField] private GameObject gift;


    private Transform playerPos;
    private GameObject player;

    private bool hasTriggered;

    private PlayerLife playerLife;
    void Start()
    {
        playerLife = FindAnyObjectByType<PlayerLife>();

    }

    void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
        if(player != null)
        {
            playerPos = player.GetComponent<Transform>();
        }

        if (hasTriggered)
        {
            Debug.Log("HasBennDetected");

            thisEnter.canEnterHouse = false;
            playerLife.OnFail();
            playerPos.position = outHouse.position;
            Destroy(gift);
            hasTriggered = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player_Movement player = collision.GetComponent<Player_Movement>();

            if (player.IsDetectable)
            {
                Debug.Log("Player has been detected");
                hasTriggered = true;
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player_Movement player = collision.GetComponent<Player_Movement>();

            if (player.IsDetectable)
            {
                Debug.Log("Player has been detected");

                hasTriggered = true;
            }
        }
    }
}
