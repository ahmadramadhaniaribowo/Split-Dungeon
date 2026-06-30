using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class LeaderboardUI : MonoBehaviour
{
    public Transform container;      // tempat spawn text
    public GameObject entryPrefab;   // prefab text score

    void Start()
    {
        var scores = LeaderboardManager.instance.data.scores;

        for (int i = 0; i < scores.Count; i++)
        {
            GameObject obj = Instantiate(entryPrefab, container);
            TextMeshProUGUI txt = obj.GetComponent<TextMeshProUGUI>();

            txt.text = $"{i + 1}.   {scores[i]}";
        }
    }
}
