using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class CutsceneController : MonoBehaviour
{
    public PlayableDirector director;

    public string tutorialScene = "TutorialScene";
    public string gameScene = "Game";

    private void Start()
    {
        director.stopped += OnCutsceneFinished;
    }

    private void OnCutsceneFinished(PlayableDirector obj)
    {
        GoToNextScene();
    }

    public void Skip()
    {
        director.Stop();
        GoToNextScene();
    }

    private void GoToNextScene()
    {
        if (PlayerPrefs.GetInt("TUTORIAL_DONE", 0) == 1)
        {
            SceneManager.LoadScene(gameScene);
        }
        else
        {
            SceneManager.LoadScene(tutorialScene);
        }
    }
}
