using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class Collectible : MonoBehaviour
{
    public float floatAmplitude = 0.2f; // qué tanto sube/baja
    public float floatSpeed = 2f;

    public float fadeDuration = 0.4f;

    private Vector3 startPos;
    private bool isCollected = false;
    private SpriteRenderer sr;
    private Collider2D col;

    void Start()
    {
        startPos = transform.position;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = startPos + new Vector3(0, yOffset, 0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;

        if (collision.CompareTag("Player"))
        {
            isCollected = true;

            ItemCollector collector = collision.GetComponent<ItemCollector>();
            if (collector != null)
                collector.CollectItem();

            StartCoroutine(CollectAnimation());
        }
    }

    IEnumerator CollectAnimation()
    {
        col.enabled = false;

        float time = 0;
        Color originalColor = sr.color;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            float alpha = Mathf.Lerp(1f, 0f, time / fadeDuration);
            sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

            transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 1.3f, time / fadeDuration);

            yield return null;
        }

        Destroy(gameObject);
    }
}