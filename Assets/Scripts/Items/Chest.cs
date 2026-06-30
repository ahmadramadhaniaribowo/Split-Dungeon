using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour
{
    public KeyCode openKey = KeyCode.Q;
    public GameObject openText;

    private ItemDropper itemDropper;

    private bool openRange = false;
    private bool isOpened = false;

    // Start is called before the first frame update
    void Start()
    {
        itemDropper = GetComponent<ItemDropper>();

        if (openText != null)
            openText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (openRange && !isOpened && Input.GetKeyDown(openKey))
        {
            OpenChest();
        }
    }

    void OpenChest()
    {
        isOpened = true;

        if (openText != null)
            openText.SetActive(false);

        if (itemDropper != null)
            itemDropper.DropItem();

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            openRange = true;
            if (!isOpened && openText != null)
                openText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            openRange = false;
            if (openText != null)
                openText.SetActive(false);
        }
    }
}
