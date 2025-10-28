using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class MainMenu : MonoBehaviour
{
    public Canvas MMCanvas;
    public Canvas OptionsCanvas;
    public GameObject MMLastCanvas;

    public void Play()
    {
        MMCanvas.gameObject.SetActive(false);
        MMLastCanvas.gameObject.SetActive(false);
        Time.timeScale = 1;
    }

    public void Options()
    {
        OptionsCanvas.gameObject.SetActive(true);
        MMCanvas.gameObject.SetActive(false);
        MMLastCanvas.gameObject.SetActive(true);
    }
}
