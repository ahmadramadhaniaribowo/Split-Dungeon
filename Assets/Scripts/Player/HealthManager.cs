using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;


public class HealthManager : MonoBehaviour
{
    [Header("UI Settings")]
    public Image healthBar;
    public GameObject DeadUI;
    public Button restartBtn;
    public Button quitBtn;
    public Button leaderboardBtn;
    public GameObject inventoryHotbar;
    public Image armorBar; 

    [Header("Health Settings")]
    public float maxHealth = 15f;
    public float healthAmount;


    public ArmorManager armor;


    void Start()
    {

        healthAmount = maxHealth;

        healthBar = GameObject.Find("Health").GetComponent<Image>();
        armorBar = GameObject.Find("Armor").GetComponent<Image>();
        
        
    }
    public void TakeDamage(float damage)
    {
        float finalDamage = damage;

        // Kurangi armor dulu
        if (armor != null)
        {
            finalDamage = armor.GetDamage(finalDamage);
        }


        if (finalDamage > 0)
        {
            healthAmount -= finalDamage;
            healthAmount = Mathf.Clamp(healthAmount, 0, maxHealth);
            healthBar.fillAmount = healthAmount / maxHealth;
        }


        if (healthAmount <= 0)
        {
           
            ScoreManager sm = gameObject.GetComponent<ScoreManager>();
            sm.lb = GameObject.Find("LeaderboardManager").GetComponent<LeaderboardSystem>();
            sm.lb.SaveScore(sm.score);

            SceneManager.LoadScene("LeaderboardScene");
        }
    }

    void OnRestartClicked()
    {
        DeadUI.SetActive(false);
        SceneManager.LoadScene("Game");
    }

    void OnQuitClicked()
    {
        DeadUI.SetActive(false);
        SceneManager.LoadScene("MainMenu");
    }

    void OnLeaderboardClicked()
    {
        DeadUI.SetActive(false);
        SceneManager.LoadScene("LeaderboardScene");
    }

    public void Heal(float healAmount)
    {
        healthAmount += healAmount;
        healthAmount = Mathf.Clamp(healthAmount, 0, maxHealth);
        healthBar.fillAmount = healthAmount / maxHealth;
    }

}
