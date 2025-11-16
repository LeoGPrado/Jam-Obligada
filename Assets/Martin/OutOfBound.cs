using UnityEngine;

public class OutOfBound : MonoBehaviour
{
    [SerializeField] private Transform respawnPos;
    private PlayerLife playerLife;
    private Transform playerPos;
    private GameObject player;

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
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerLife.OnFail();
            playerPos.position = respawnPos.position;
        }
    }
}
