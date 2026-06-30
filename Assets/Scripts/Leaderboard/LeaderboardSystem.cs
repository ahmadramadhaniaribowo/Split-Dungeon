using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.SceneManagement;

[System.Serializable]
public class ScoreEntry
{
    public string playerName;
    public int score;
}

[System.Serializable]
public class ScoreList
{
    public List<ScoreEntry> scoreList = new List<ScoreEntry>();
}

public class LeaderboardSystem : MonoBehaviour
{
    private const string KEY = "ScoreJSON";

    [Header("Leaderboard UI")]
    public Transform container;
    public GameObject entryPrefab;

    private ScoreList listA = new ScoreList();

    [Header("Your Score UI")]
    public TextMeshProUGUI yourScoreText;

    public void SaveScore(int newScore)
    {
        LoadData();

        ScoreEntry entry = new ScoreEntry();
        Debug.Log("Nama yang tertera: " + PlayerPrefs.GetString("PLAYER_NAME"));
        entry.playerName = PlayerPrefs.GetString("PLAYER_NAME", "Unknown");
        entry.score = newScore;

        listA.scoreList.Add(entry);

        // Urutkan berdasarkan score (desc)
        listA.scoreList = listA.scoreList
            .OrderByDescending(s => s.score)
            .ToList();

        PlayerPrefs.SetInt("LAST_SCORE", newScore);

        SaveJSON(); 
    }


    private void LoadData()
    {
        // Tahap 1: cek PlayerPrefs
        if (PlayerPrefs.HasKey(KEY))
        {
            string json = PlayerPrefs.GetString(KEY);
            listA = JsonUtility.FromJson<ScoreList>(json);
            return;
        }

        // Tahap 2: cek file JSON dari folder Resources
        TextAsset jsonFile = Resources.Load<TextAsset>("default_scores");
        if (jsonFile != null)
        {
            listA = JsonUtility.FromJson<ScoreList>(jsonFile.text);
            return;
        }

        // Tahap 3: Tidak ada JSON sama sekali = buat list kosong
        listA = new ScoreList();
    }


    private void SaveJSON()
    {
        string json = JsonUtility.ToJson(listA);
        PlayerPrefs.SetString(KEY, json);

        PlayerPrefs.Save();
    }


    private void Start()
    {
        if (container == null)
            return;   // bukan scene leaderboard

        LoadData();
        ShowLeaderboard();
        ShowYourScore();
    }

    private void ShowLeaderboard()
    {
        foreach (Transform child in container)
            Destroy(child.gameObject);

        var top3 = listA.scoreList
            // hapus duplikat (nama + score sama)
            .GroupBy(s => new { s.playerName, s.score })
            .Select(g => g.First())

            // urutkan score tertinggi
            .OrderByDescending(s => s.score)

            // ambil 3 saja
            .Take(3)
            .ToList();

        for (int i = 0; i < top3.Count; i++)
        {
            GameObject obj = Instantiate(entryPrefab, container);
            TextMeshProUGUI text = obj.GetComponent<TextMeshProUGUI>();

            text.text = $"{i + 1}. {top3[i].playerName}  -  {top3[i].score}";
        }
    }

    private void ShowYourScore()
    {
        if (yourScoreText == null) return;

        string playerName = PlayerPrefs.GetString("PLAYER_NAME", "Unknown");
        int myScore = PlayerPrefs.GetInt("LAST_SCORE", 0);

        yourScoreText.text = $"Your score:\n{playerName} - {myScore}";
    }

    public void RetryGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        SceneManager.LoadScene("MainMenuScene");
    }

}
