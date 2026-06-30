using System.Collections;
using UnityEngine;
using TMPro;

public class PickupNotification : MonoBehaviour
{
    public static PickupNotification instance;

    public TextMeshProUGUI notificationText;
    public CanvasGroup canvasGroup;
    public float showDuration = 2f;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        canvasGroup.alpha = 0;
    }

    public void Show(string message)
    {
        if (!gameObject.activeInHierarchy) return;

        StopAllCoroutines();
        StartCoroutine(ShowRoutine(message));
    }

    IEnumerator ShowRoutine(string message)
    {
        notificationText.text = message;
        canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(showDuration);

        canvasGroup.alpha = 0f;
    }
}
