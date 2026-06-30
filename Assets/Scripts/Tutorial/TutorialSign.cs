using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TutorialSign : MonoBehaviour
{
    [TextArea]
    public string tutorialMessage;

    public GameObject tutorialTextObject;
    private TextMeshProUGUI tutorialTMP;

    private void Start()
    {
        tutorialTMP = tutorialTextObject.GetComponent<TextMeshProUGUI>();
        tutorialTMP.text = tutorialMessage;
        tutorialTextObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        tutorialTextObject.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        tutorialTextObject.SetActive(false);
    }
}
