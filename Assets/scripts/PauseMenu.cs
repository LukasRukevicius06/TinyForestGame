using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public Canvas MMCanvas;
    public Canvas OptionsCanvas;
    public Canvas PauseMenuCanvas;

    public void Resume()
    {
        PauseMenuCanvas.gameObject.SetActive(false);
        Time.timeScale = 1;
    }

    public void MainMenu()
    {
        MMCanvas.gameObject.SetActive(true);
        PauseMenuCanvas.gameObject.SetActive(false);
        SceneManager.LoadScene(0);
    }

    public void Options()
    {
        OptionsCanvas.gameObject.SetActive(true);
        PauseMenuCanvas.gameObject.SetActive(false);
    }

    public void Update()
    {
        if (Input.GetKeyDown("escape"))
        {
            PauseMenuCanvas.gameObject.SetActive(false);
            Time.timeScale = 1;
        }
    }
}
