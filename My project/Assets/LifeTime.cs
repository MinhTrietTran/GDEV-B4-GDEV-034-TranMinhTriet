using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeTime : MonoBehaviour
{
    [SerializeField] private float minLifetime = 8f;
    [SerializeField] private float maxLifetime = 9f;

    private bool isResolved = false;

    void Start()
    {
        float lifetime = Random.Range(minLifetime, maxLifetime);
        Invoke(nameof(HandleTimeout), lifetime);
    }

    private void HandleTimeout()
    {
        if (isResolved) return;

        isResolved = true;
        GameManager.Instance.IncrementDead();
        Destroy(gameObject);
    }

    public void MarkAsResolved()
    {
        isResolved = true;
    }
}
