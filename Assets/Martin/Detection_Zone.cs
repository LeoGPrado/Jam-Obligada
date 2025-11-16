using UnityEngine;

public class Detection_Zone : MonoBehaviour
{
    [SerializeField] private GameObject person;
    [SerializeField] private float checkDuration;
    [SerializeField] private float timeBtwCheck;
    private float timer;

    [SerializeField] private GameObject chekingZone;

    private Animator anim;

    private bool checking;
    private void Start()
    {
        anim = person.GetComponent<Animator>();
    }

    private void Update()
    {
        if (checking)
        {
            chekingZone.SetActive(true);
            anim.SetBool("peaking", true);
        }
        else
        {
            chekingZone.SetActive(false);
            anim.SetBool("peaking", false);
        }

        //--->Timer

        timer -= Time.deltaTime;

        if (!checking)
        {
            if (timer <= 0f)
            {
                checking = true;
                timer = checkDuration; 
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
}
