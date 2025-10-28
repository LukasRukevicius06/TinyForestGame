using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CheckForPause : MonoBehaviour
{

    public Canvas PauseMenu;
    public Canvas MainMenu;
    public GameObject MMLastCanvas;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("escape") && MainMenu.gameObject.activeSelf == false && MMLastCanvas.activeSelf == false)
        {
            PauseMenu.gameObject.SetActive(true);
            Time.timeScale = 0;
        }
    }
}
