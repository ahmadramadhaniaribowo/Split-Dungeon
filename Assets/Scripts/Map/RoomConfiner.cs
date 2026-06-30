using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class RoomConfiner : MonoBehaviour
{
    CinemachineConfiner2D confiner;

    private void Start()
    {
        confiner = Camera.main.GetComponent<CinemachineConfiner2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // cari collider room
        var roomCollider = transform.parent.GetComponent<BoxCollider2D>();
        confiner.m_BoundingShape2D = roomCollider;
    }
}
