using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Goal : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ItemCollector collector = collision.GetComponent<ItemCollector>();

            if (collector != null && collector.itemsCollected >= collector.totalItems)
            {
                gameManager.WinGame();
            }
        }
    }
}