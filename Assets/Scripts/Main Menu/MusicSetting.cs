using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicSetting : MonoBehaviour
{
    private Toggle toggle;

    void Start()
    {
        toggle = GetComponent<Toggle>();

        // Sinkron status toggle dari PlayerPrefs
        toggle.isOn = PlayerPrefs.GetInt("music_on", 1) == 1;

        // Dengarkan perubahan toggle
        toggle.onValueChanged.AddListener(OnToggleChanged);
    }

    void OnToggleChanged(bool value)
    {
        if (VolumeSetting.instance != null)
        {
            VolumeSetting.instance.ToggleMusic(value);
        }
        else
        {
            Debug.LogWarning("VolumeSetting instance tidak ditemukan!");
        }
    }
}
