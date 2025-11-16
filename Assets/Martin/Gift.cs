using UnityEngine;
using UnityEngine.Events;

public class Gift : MonoBehaviour
{
    [SerializeField] private float minsDistance;
    [SerializeField] private GameObject gift;
    [SerializeField] private GameObject replacedGift;
    [SerializeField] private UnityEvent action;

    private bool inRange;
    private bool hasStartedQTE;

    private Transform player;
    private QuickTimeEvent QTE;
    void Start()
    {
        QTE = FindAnyObjectByType<QuickTimeEvent>();

        gift.SetActive(true);
        replacedGift.SetActive(false);
    }

    void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        }
        CheckDistance();
        GetInput();
    }

    private void CheckDistance()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        if(distance <= minsDistance)
        {
            inRange = true;
        }
        else
        {
            inRange = false;
        }
    }

    private void GetInput()
    {
        if (inRange && !hasStartedQTE)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                StartReplaceGift();
            }
        }
    }

    private void StartReplaceGift()
    {
        QTE.StartQTE(action);
        hasStartedQTE = true;
    }

    public void ChangeGift()
    {
        gift.SetActive(false);
        replacedGift.SetActive(true);
    }
}
