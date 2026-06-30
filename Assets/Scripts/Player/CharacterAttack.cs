using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CharacterAttack : MonoBehaviour
{
    bool stat;
    //public TextMeshProUGUI statTMP;
    public GameObject punch, range;
    public int punchDmg;
    public int rangeDmg;

    public TextMeshProUGUI meleeStatText;
    public TextMeshProUGUI rangeStatText;

    public float rangeCooldown = 1f; // 0.5 detik antar tembakan
    private float nextRangeTime = 0f;

    public float meleeCooldown = 0.5f;
    private bool isMeleeReady = true;

    public Image meleeIcon;
    public Image rangeIcon;

    public Color activeColor = Color.white;
    public Color inactiveColor = new Color(1, 1, 1, 0.3f);



    void Start()
    {
        GameObject meleeObj = GameObject.Find("MeeleWeapon");
        if (meleeObj != null)
        {
            meleeIcon = meleeObj.GetComponent<Image>();
        }
        else
        {
            meleeIcon = null;
        }

        GameObject rangeObj = GameObject.Find("RangeWeapon");
        if (rangeObj != null)
        {
            rangeIcon = rangeObj.GetComponent<Image>();
        }
        else
        {
            rangeIcon = null;
        }
        stat = false;
        punch.SetActive(false);
        punchDmg = 2;
        rangeDmg = 2;
        meleeStatText = GameObject.Find("StatMelee").GetComponent<TextMeshProUGUI>();
        rangeStatText = GameObject.Find("StatRange").GetComponent<TextMeshProUGUI>();

        UpdateStatUI();

    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            ChangeAttack();
        }
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (stat)
            {
                RangeAttack();
            }
            else
            {
                StartCoroutine(MeleeAttack());
            }
        }
    }
    void ChangeAttack()
    {
        stat = !stat;

        if(meleeIcon != null || rangeIcon != null)
        {
            if (stat)
            {
                meleeIcon.color = inactiveColor;
                rangeIcon.color = activeColor;
            }
            else
            {
                meleeIcon.color = activeColor;
                rangeIcon.color = inactiveColor;
            }
        }
    }


    IEnumerator MeleeAttack()
    {
        if (!isMeleeReady)
            yield break;

        isMeleeReady = false;

        PPlayer1 pPunch = punch.GetComponent<PPlayer1>();
        pPunch.dmg = punchDmg;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;
        Vector3 direction = mousePos - transform.position;
        direction.Normalize();

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        angle += -90f;

        Vector3 punchPosition = transform.position + direction * 1f;

        punch.transform.position = punchPosition;
        punch.transform.rotation = Quaternion.Euler(0, 0, angle);

        punch.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        punch.SetActive(false);

        punch.transform.localPosition = Vector3.zero;
        punch.transform.rotation = Quaternion.identity;

        yield return new WaitForSeconds(meleeCooldown);
        isMeleeReady = true;
    }


    void RangeAttack()
    {

        if (Time.time < nextRangeTime)
            return;

        nextRangeTime = Time.time + rangeCooldown;

        PPlayer2 pRange = range.GetComponent<PPlayer2>();
        pRange.dmg = rangeDmg;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;
        Vector3 direction = (mousePos - transform.position).normalized;

        GameObject projectile = Instantiate(range, transform.position, Quaternion.identity);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        angle -= 90f;
        projectile.transform.rotation = Quaternion.Euler(0, 0, angle);

        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        rb.velocity = direction * 5f;

        Destroy(projectile, 2f);
    }

    public void UpdateStatUI()
    {
        if (meleeStatText != null)
            meleeStatText.text = "Melee Dmg : " + punchDmg;

        if (rangeStatText != null)
            rangeStatText.text = "Range Dmg : " + rangeDmg;
    }


}
