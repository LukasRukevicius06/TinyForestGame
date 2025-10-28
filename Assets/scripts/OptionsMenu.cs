using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptionsMenu : MonoBehaviour
{
    public Canvas OptionsCanvas;
    public Canvas MMCanvas;
    public GameObject MMLastCanvas;
    public Canvas PauseMenu;

    public void Back()
    {
        if (MMLastCanvas.activeSelf == true)
        {
            OptionsCanvas.gameObject.SetActive(false);
            MMCanvas.gameObject.SetActive(true);
        }
        if (MMLastCanvas.activeSelf == false)
        {
            OptionsCanvas.gameObject.SetActive(false);
            PauseMenu.gameObject.SetActive(true);
        }

        
    }

    void Update()
    {
        if(Input.GetKeyDown("escape") && MMLastCanvas.activeSelf == true)
        {
            OptionsCanvas.gameObject.SetActive(false);
            MMCanvas.gameObject.SetActive(true);
        }

        if (Input.GetKeyDown("escape") && MMLastCanvas.activeSelf == false)
        {
            OptionsCanvas.gameObject.SetActive(false);
            PauseMenu.gameObject.SetActive(true);
        }
    }
}
