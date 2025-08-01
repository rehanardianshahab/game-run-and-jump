using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointsManagerScript : MonoBehaviour
{
    [Header("Poin")]
    [SerializeField] public List<Vector3> ListPosition;
    [SerializeField] public GameObject prefab;
    public GameObject player; // Tambahkan ini untuk assign player ke prefab

    public Vector3 CurrentPosition => _currentPosition;
    private Vector3 _currentPosition;
    private bool _gameStarted;

    void Start()
    {
        _gameStarted = true;
        _currentPosition = transform.position;

        SpawnAllPoin(); // 🔁 Panggil method spawn
    }

    public Vector3 GetWaypointPosition(int index)
    {
        return CurrentPosition + ListPosition[index];
    }

    public int TotalListPoin()
    {
        return ListPosition.Count;
    }

    private void OnDrawGizmos()
    {
        if (!_gameStarted && transform.hasChanged)
        {
            _currentPosition = transform.position;
        }

        for (int i = 0; i < TotalListPoin(); i++)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(ListPosition[i] + _currentPosition, 0.5f);
        }
    }

    // 🔁 Method untuk membuat poin
    private void SpawnAllPoin()
    {
        for (int i = 0; i < TotalListPoin(); i++)
        {
            Vector3 spawnPos = GetWaypointPosition(i);
            GameObject pointInstance = Instantiate(prefab, spawnPos, Quaternion.identity, transform);
            pointInstance.name = "PoinKe_" + i;

            // 🧠 Assign player ke PoinScript
            PoinScript pointScript = pointInstance.GetComponent<PoinScript>();
            if (pointScript != null && player != null)
            {
                pointScript.player = player;
            }
        }
    }
}
