using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ArmorManager : MonoBehaviour
{
    public Image armor;
    public float maxArmor = 15;
    public float currArmor = 0;

    // Start is called before the first frame update
    void Start()
    {
        armor = GameObject.Find("Armor").GetComponent<Image>();
        UpdateArmor();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddArmor(int amount)
    {
        currArmor += amount;
        currArmor = Mathf.Clamp(currArmor, 0, maxArmor);
        UpdateArmor();
    }

    public void ReduceArmor(int damage)
    {
        currArmor -= damage;
        currArmor = Mathf.Clamp(currArmor, 0, maxArmor);
        UpdateArmor();
    }

    public void UpdateArmor()
    {
        if(armor != null)
        {
            float fillValue = (float)currArmor / maxArmor;
            armor.fillAmount = fillValue; 
            Debug.Log("Armor Nambah" + fillValue.ToString());
        }
        else
        {
            Debug.Log("Armor Null");
        }
    }

    public float GetDamage(float dmg)
    {
        if (currArmor > 0)
        {
            // damage yang diserap armor
            float absorbed = Mathf.Min(currArmor, dmg);

            // kurangi armor
            currArmor -= absorbed;

            // kurangi damage yang masuk ke health
            dmg -= absorbed;

            UpdateArmor();
        }

        // return sisa damage (bisa 0 atau lebih)
        return dmg;
    }
}
