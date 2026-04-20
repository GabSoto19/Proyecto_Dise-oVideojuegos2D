using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;

    public float floatAmplitude = 0.3f;   
    public float floatFrequency = 3f;     

    private int direction = 1;
    private float startY;

    void Start()
    {
        startY = transform.position.y;
    }

    void Update()
    {
        float moveX = direction * speed * Time.deltaTime;

        // flotación MÁS NOTORIA
        float newY = startY + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;

        transform.position = new Vector3(transform.position.x + moveX, newY, transform.position.z);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            direction *= -1;
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerMovement>().TakeDamage(1);
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();

            if (player != null)
            {
                player.TakeDamage(10);
            }
        }
    }

}