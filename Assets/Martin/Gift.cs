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
    public bool replaced = false;
    public bool isFail = false;

    private Transform player;
    private Player_Movement player_Move;
    private Animator anim;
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
            anim = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<Animator>();
            player_Move = GameObject.FindGameObjectWithTag("Player").GetComponent<Player_Movement>();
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
                anim.SetBool("grab", true);
                player_Move.canMove = false;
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
        anim.SetBool("grab", false);
        player_Move.canMove = true;
        gift.SetActive(false);
        replacedGift.SetActive(true);
        replaced = true;
    }
}
