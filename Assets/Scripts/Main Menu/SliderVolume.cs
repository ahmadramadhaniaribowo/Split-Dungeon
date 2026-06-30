using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SliderVolume : MonoBehaviour
{
    VolumeSetting volumeSet;
    Slider slider;

    // Start is called before the first frame update
    void Start()
    {
        slider = gameObject.GetComponent<Slider>();
        volumeSet = VolumeSetting.instance;
        slider.onValueChanged.AddListener(delegate { volumeSet.setVolume(slider.value); });

        if (PlayerPrefs.HasKey("volume"))
        {
            Debug.Log(PlayerPrefs.GetFloat("volume", 0));
            slider.value = PlayerPrefs.GetFloat("volume", 0);

        }
    }

    public void ButtonBack()
    {
        SceneManager.LoadScene("MainMenuScene");
    }

}
