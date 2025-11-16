using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gift_Manager : MonoBehaviour
{
    [SerializeField] private string nextLevel;
    private List<Gift> validGifts = new List<Gift>();

    void Start()
    {
        GameObject[] giftObjects = GameObject.FindGameObjectsWithTag("Gift");

        foreach (GameObject obj in giftObjects)
        {
            Gift g = obj.GetComponent<Gift>();
            if (g != null)
                validGifts.Add(g);
        }

        Debug.Log("Total gifts at start: " + validGifts.Count);
    }

    void Update()
    {
        CleanDestroyedGifts();   // NEW ADDITION
        CheckIfAllReplaced();
    }

    /// <summary>
    /// Removes gifts that were destroyed by ZoneTrigger
    /// </summary>
    private void CleanDestroyedGifts()
    {
        for (int i = validGifts.Count - 1; i >= 0; i--)
        {
            if (validGifts[i] == null) // destroyed
            {
                validGifts.RemoveAt(i);
                Debug.Log("Gift auto-removed (destroyed). Remaining: " + validGifts.Count);
            }
        }
    }

    private void CheckIfAllReplaced()
    {
        if (validGifts.Count == 0) return;

        foreach (Gift g in validGifts)
        {
            if (!g.replaced)
                return;
        }

        Debug.Log("WIN!");
        SceneManager.LoadScene(nextLevel);
    }
}
