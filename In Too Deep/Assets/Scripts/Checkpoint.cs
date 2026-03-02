using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CheckpointController : MonoBehaviour
{
    [SerializeField] private player _player;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UIController ui = FindObjectOfType<UIController>();
            ui.SetRespawnPoint(transform);
        }
    }
}

