using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ItemCollector : MonoBehaviour
{
    public int itemsCollected = 0;
    public int totalItems = 5;

    [Header("UI")]
    public Text itemText;
    public Transform iconTransform; // referencia al ícono

    void Start()
    {
        UpdateUI();
    }

    public void CollectItem()
    {
        itemsCollected++;
        UpdateUI();

        // ✨ animación del ícono
        if (iconTransform != null)
        {
            StartCoroutine(IconPop());
        }
    }

    void UpdateUI()
    {
        itemText.text = itemsCollected + "/" + totalItems;
    }

    IEnumerator IconPop()
    {
        Vector3 originalScale = iconTransform.localScale;
        Vector3 targetScale = originalScale * 1.3f;

        float duration = 0.1f;
        float time = 0;

        // agrandar
        while (time < duration)
        {
            time += Time.deltaTime;
            iconTransform.localScale = Vector3.Lerp(originalScale, targetScale, time / duration);
            yield return null;
        }

        time = 0;

        // volver a tamaño normal
        while (time < duration)
        {
            time += Time.deltaTime;
            iconTransform.localScale = Vector3.Lerp(targetScale, originalScale, time / duration);
            yield return null;
        }

        iconTransform.localScale = originalScale;
    }
}