using UnityEngine;
using UnityEngine.Tilemaps;

public class HouseVisibility : MonoBehaviour
{
    [SerializeField] private Tilemap foregroundTilemap;
    [SerializeField] private float fadeSpeed = 5f;

    private float targetAlpha = 1f;
    private Color currentColor;

    private void Start()
    {
        currentColor = foregroundTilemap.color;
    }

    private void Update()
    {
        currentColor.a = Mathf.Lerp(currentColor.a, targetAlpha, Time.deltaTime * fadeSpeed);
        foregroundTilemap.color = currentColor;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            targetAlpha = 0f;   // fade out
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            targetAlpha = 1f;   // fade in
    }
}
