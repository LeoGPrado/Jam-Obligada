using UnityEngine;

public class Detection_Zone : MonoBehaviour
{
    [SerializeField] private float checkDuration;
    [SerializeField] private float timeBtwCheck;
    private float timer;

    [SerializeField] private GameObject chekingZone;

    private bool checking;
    private bool hasTriggered = false;

    private void Update()
    {
        if (checking)
        {
            chekingZone.SetActive(true);
        }
        else
        {
            chekingZone.SetActive(false);
        }

        //--->Timer

        timer -= Time.deltaTime;

        if (!checking)
        {
            if (timer <= 0f)
            {
                checking = true;
                timer = checkDuration;  // start checking
            }
        }
        else
        {
            // Currently checking
            if (timer <= 0f)
            {
                checking = false;
                timer = timeBtwCheck;   // wait before next check
            }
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
