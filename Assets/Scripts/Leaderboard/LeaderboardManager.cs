using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class LeaderboardData
{
    public List<int> scores = new List<int>();
}

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager instance;
    private const string KEY = "Leaderboard";

    public LeaderboardData data = new LeaderboardData();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            LoadLeaderboard();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddScore(int score)
    {
        data.scores.Add(score);

        // sort tertinggi ke terendah
        data.scores.Sort((a, b) => b.CompareTo(a));

        // batasi hanya 10 skor tertinggi
        if (data.scores.Count > 10)
            data.scores.RemoveRange(10, data.scores.Count - 10);

        SaveLeaderboard();
    }

    public void SaveLeaderboard()
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(KEY, json);
    }

    public void LoadLeaderboard()
    {
        if (PlayerPrefs.HasKey(KEY))
        {
            string json = PlayerPrefs.GetString(KEY);
            data = JsonUtility.FromJson<LeaderboardData>(json);
        }
    }
}
