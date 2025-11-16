using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerLife : MonoBehaviour
{
    [Header("Life Settings")]
    [SerializeField] private int totalLife = 3;
    private int currentLife;

    [Header("Heart UI")]
    [SerializeField] private Image[] heartImages; // 3 hearts
    [SerializeField] private Sprite heartFull;
    [SerializeField] private Sprite heartEmpty;
    void Start()
    {
        currentLife = totalLife;
        UpdateUI();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //---> Is called for another scripts
    public void OnFail()
    {
        currentLife--;
        UpdateUI();

        if (currentLife == 0)
        {
            SceneManager.LoadScene("Derrota");
        }
    }
    private void UpdateUI()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < currentLife)
                heartImages[i].sprite = heartFull;
            else
                heartImages[i].sprite = heartEmpty;
        }
    }
}
