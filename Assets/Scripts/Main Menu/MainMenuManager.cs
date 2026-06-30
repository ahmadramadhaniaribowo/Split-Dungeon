using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public TMP_InputField nameInput;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public void OnClickPlay()
    {
        SceneManager.LoadScene("InputNameScene");
    }

    public void OnClickCredits()
    {
        SceneManager.LoadScene("CreditsScene");
    }
    public void OnClickExit()
    {
        Application.Quit();
    }

    public void OnClickBack()
    {
        SceneManager.LoadScene("MainMenuScene");
    }

    public void OnClickLeaderboard()
    {
        SceneManager.LoadScene("LeaderboardScene");
    }

    public void OnClickOptions()
    {
        StartCoroutine(DelayToOption());
    }

    public void OnClickSubmit()
    {
        string playerName = nameInput.text;

        if (string.IsNullOrWhiteSpace(playerName))
        {
            Debug.Log("Nama tidak boleh kosong!");
            return;
        }

        PlayerPrefs.SetString("PLAYER_NAME", nameInput.text);
        PlayerPrefs.Save();
        Debug.Log("Nama yang disimpan: " + PlayerPrefs.GetString("PLAYER_NAME"));

        // Lanjut cutscene
        LSManager.instance.SwitchToScene("Backstory");
    }

    IEnumerator DelayToOption()
    {
        yield return new WaitForSeconds(0.2f); // Delay sebelum pindah scene
        SceneManager.LoadScene("OptionMenu");
    }

    
}
