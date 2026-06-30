using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollingBackground : MonoBehaviour
{
    public float moveAmount = 0.1f;
    public float moveSpeed = 1f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * moveSpeed) * moveAmount;
        float y = Mathf.Cos(Time.time * moveSpeed * 0.6f) * moveAmount;

        transform.position = startPos + new Vector3(x, y, 0);
    }

    //[SerializeField] private RawImage img;
    //[SerializeField] private float x, y;

    //// Update is called once per frame
    //void Update()
    //{
    //    img.uvRect = new Rect(img.uvRect.position + new Vector2(x, y) * Time.deltaTime, img.uvRect.size);

    //}
}
