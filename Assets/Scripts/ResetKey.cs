using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetKey : MonoBehaviour
{
    public void ResetTutorial()
    {
        PlayerPrefs.DeleteKey("TUTORIAL_DONE");
        PlayerPrefs.DeleteKey("PLAYER_NAME");
        Debug.Log("Tutorial reset (DEV)");
    }
}
