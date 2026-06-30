using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialPrefs : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("TUTORIAL TRIGGERED");

            PlayerPrefs.SetInt("TUTORIAL_DONE", 1);
            PlayerPrefs.Save();

            SceneManager.LoadScene("Game");
        }
    }
}
