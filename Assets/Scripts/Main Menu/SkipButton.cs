using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkipButton : MonoBehaviour
{
    public GameObject skipBtn;
    bool hasClicked = false;

    void Update()
    {
        if (!hasClicked && Input.GetMouseButtonDown(0))
        {
            skipBtn.SetActive(true);
            hasClicked = true;
        }
    }
}
