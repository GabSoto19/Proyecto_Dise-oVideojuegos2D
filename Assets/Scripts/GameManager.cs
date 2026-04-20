using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverUI;

    public PlayerRespawn playerRespawn;

    public GameObject winUI;

    public void WinGame()
    {
        winUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void GameOver()
    {
        gameOverUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RespawnFromCheckpoint()
    {
        Time.timeScale = 1f;
        gameOverUI.SetActive(false);

        playerRespawn.RespawnAtCheckpoint();
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}