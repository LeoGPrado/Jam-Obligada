using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class QuickTimeEvent : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform bar;
    [SerializeField] private RectTransform arrow;
    [SerializeField] private RectTransform successZonePrefab;

    [Header("Settings")]
    [SerializeField] private float arrowSpeed = 2f;
    [SerializeField] private int stagesRequired = 3;
    [SerializeField] private float zoneWidth = 70f;
    [SerializeField] private KeyCode inputKey = KeyCode.X;
    [SerializeField] private float succesRadius = 45f;
    [SerializeField] private Color completedColor = Color.green;

    private List<RectTransform> activeZones = new List<RectTransform>();
    private HashSet<RectTransform> completedZones = new HashSet<RectTransform>();

    private int currentStage = 0;
    private bool qteActive = false;

    private float arrowPos = 0f;
    private float barWidth;

    private UnityEvent onEndEvent;

    void Start()
    {
        barWidth = bar.rect.width;
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (!qteActive) return;

        MoveArrow();
        CheckInput();
    }

    public void StartQTE(UnityEvent action)
    {
        gameObject.SetActive(true);
        ResetQTE();
        GenerateRandomZones();
        qteActive = true;
        onEndEvent = action;
    }

    private void ResetQTE()
    {
        currentStage = 0;
        arrowPos = 0f;

        completedZones.Clear();

        foreach (var z in activeZones)
            Destroy(z.gameObject);

        activeZones.Clear();
    }

    private void GenerateRandomZones()
    {
        float halfZone = zoneWidth / 2f;
        float halfBar = barWidth / 2f;

        activeZones.Clear();

        for (int i = 0; i < stagesRequired; i++)
        {
            float randomX;
            bool valid;
            int attempts = 0;

            do
            {
                valid = true;
                attempts++;

                randomX = Random.Range(-halfBar + halfZone, halfBar - halfZone);

                foreach (var z in activeZones)
                {
                    float distance = Mathf.Abs(randomX - z.anchoredPosition.x);
                    if (distance < zoneWidth * 1.4f)
                    {
                        valid = false;
                        break;
                    }
                }

                if (attempts > 20)
                    break;

            } while (!valid);

            RectTransform zone = Instantiate(successZonePrefab, bar.transform);
            zone.sizeDelta = new Vector2(zoneWidth, zone.sizeDelta.y);
            zone.anchoredPosition = new Vector2(randomX, 0);

            activeZones.Add(zone);
        }
    }

    private void MoveArrow()
    {
        arrowPos = Mathf.PingPong(Time.time * arrowSpeed, 1f);
        float x = Mathf.Lerp(-barWidth / 2f, barWidth / 2f, arrowPos);

        arrow.anchoredPosition = new Vector2(x, arrow.anchoredPosition.y);
    }

    private void CheckInput()
    {
        if (!Input.GetKeyDown(inputKey)) return;

        RectTransform zone = activeZones[currentStage];

        // already completed? ignore click
        if (completedZones.Contains(zone))
            return;

        if (IsInsideZone(zone))
        {
            MarkZoneCompleted(zone);

            Debug.Log("Hit");
            currentStage++;

            if (currentStage >= stagesRequired)
                CompleteQTE();
        }
        else
        {
            Debug.Log("Miss");
        }
    }

    private bool IsInsideZone(RectTransform zone)
    {

        float arrowX = arrow.anchoredPosition.x;
        float zoneX = zone.anchoredPosition.x;

        float distance = Mathf.Abs(arrowX - zoneX);

        return distance <= succesRadius / 2f;
    }

    private void MarkZoneCompleted(RectTransform zone)
    {
        // Change color but stay visible
        Image img = zone.GetComponent<Image>();
        img.color = completedColor;

        completedZones.Add(zone);
    }

    private void CompleteQTE()
    {
        qteActive = false;
        onEndEvent.Invoke();
        gameObject.SetActive(false);
        Debug.Log("QTE COMPLETED!");
    }
    private void FailQTE()
    {
        //Reduce life point
    }
}
