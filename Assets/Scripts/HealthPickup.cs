using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 20;

    [Header("Float Settings")]
    public float floatAmplitude = 0.2f;
    public float floatSpeed = 2f;

    [Header("Collect Animation")]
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
        // ✨ Flotación como las coronas
        if (!isCollected)
        {
            float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
            transform.position = startPos + new Vector3(0, yOffset, 0);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;

        if (collision.CompareTag("Player"))
        {
            PlayerHealth player = collision.GetComponent<PlayerHealth>();

            // ❌ No curar si está lleno
            if (player != null && player.currentHealth < player.maxHealth)
            {
                isCollected = true;

                player.Heal(healAmount);

                StartCoroutine(CollectAnimation());
            }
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
            float t = time / fadeDuration;

            // Fade
            float alpha = Mathf.Lerp(1f, 0f, t);
            sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

            // Escala
            transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 1.4f, t);

            yield return null;
        }

        Destroy(gameObject);
    }
}