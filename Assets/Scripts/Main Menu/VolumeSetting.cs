using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VolumeSetting : MonoBehaviour
{
    public AudioMixer mixer;
    public static VolumeSetting instance;
    public float volumeSound;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }

    public void Start()
    {
        if (!PlayerPrefs.HasKey("volume"))
        {
            volumeSound = 10;
            setVolume(volumeSound);
        }
        else
        {
            volumeSound = PlayerPrefs.GetFloat("volume", 0);
            setVolume(volumeSound);
        }
    }


    public void setVolume(float volume)
    {
        mixer.SetFloat("volume", volume);
        PlayerPrefs.SetFloat("volume", volume);
        Debug.Log(volume);
    }

    public void ToggleMusic(bool isOn)
    {
        PlayerPrefs.SetInt("music_on", isOn ? 1 : 0);

        if (isOn)
        {
            mixer.SetFloat("volume", volumeSound);
        }
        else
        {
            mixer.SetFloat("volume", -80f); // mute
        }
    }


}
