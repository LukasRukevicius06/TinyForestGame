using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CollisionDetection : MonoBehaviour
{
    public GameObject dialogueTrigger;

    public Canvas TutorialCanvas;
    public GameObject Player;


    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("hit");
        Player.GetComponent<PlayerMovement>().enabled = false;
        Player.GetComponent<Animator>().enabled = false;
        TutorialCanvas.gameObject.SetActive(true);
        dialogueTrigger.GetComponent<DialogueTrigger>().TriggerDialogue();
    }
}
