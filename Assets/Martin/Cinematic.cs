using Unity.Cinemachine;
using UnityEngine;

public class Cinematic : MonoBehaviour
{
    [Header("Santa")]
    [SerializeField] private GameObject santaPrefab;
    [SerializeField] private GameObject player;
    [SerializeField] private Transform playerPos;
    private GameObject santa;    // Instance of santa
    [SerializeField] private CinemachineCamera cinmaticCam;
    [SerializeField] private CinemachineCamera playerCam;

    [Header("Movement")]
    public Transform pointA;
    public Transform pointB;
    public float speed = 3f;

    [Header("Drop Settings")]
    public Transform[] dropPoints;
    public GameObject prefabToDrop;
    public float dropDistance = 0.1f;

    private bool[] dropped;
    private bool reachedEnd = false;

    private void Start()
    {
        santa = Instantiate(santaPrefab, pointA.position, Quaternion.identity);
        cinmaticCam.Follow = santa.transform;
        cinmaticCam.Priority = 10;
        dropped = new bool[dropPoints.Length];
    }

    private void Update()
    {
        if (santa == null) return;

        santa.transform.position = Vector3.MoveTowards(
            santa.transform.position,
            pointB.position,
            speed * Time.deltaTime
        );

        for (int i = 0; i < dropPoints.Length; i++)
        {
            if (dropped[i]) continue;

            float dist = Vector2.Distance(santa.transform.position, dropPoints[i].position);
            if (dist <= dropDistance)
            {
                Instantiate(prefabToDrop, dropPoints[i].position, Quaternion.identity);
                dropped[i] = true;
            }
        }

        if (!reachedEnd && santa.transform.position == pointB.position)
        {
            reachedEnd = true;
            OnReachEnd();
        }
    }

    private void OnReachEnd()
    {
        Debug.Log("Reached the final point! Cinematic complete.");
        cinmaticCam.Priority = 0;
        playerCam.Priority = 1;
        Destroy(santa);

        GameObject playerObj = Instantiate(player, playerPos.position, Quaternion.identity);
        playerCam.Follow = playerObj.transform;
        // Add your other actions here
    }
}
