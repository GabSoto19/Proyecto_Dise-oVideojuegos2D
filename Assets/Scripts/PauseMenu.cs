using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseUI;
    public GameObject pauseButton; // botón de pausa

    private bool isPaused = false;

    public void TogglePause()
    {
        if (isPaused)
            Resume();
        else
            Pause();
    }

    public void Resume()
    {
        pauseUI.SetActive(false);     // ocultar menú
        pauseButton.SetActive(true);  // mostrar botón pausa

        Time.timeScale = 1f;          // reanudar juego
        isPaused = false;
    }

    public void Pause()
    {
        pauseUI.SetActive(true);      // mostrar menú
        pauseButton.SetActive(false); // ocultar botón pausa

        Time.timeScale = 0f;          // pausar juego
        isPaused = true;
    }
}