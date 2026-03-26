using System;
using UnityEngine;

public class DeleteBullet : MonoBehaviour
{
    private Rigidbody rigidbody;

    public static event Action interactive;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();

        Destroy(gameObject, 2f);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            interactive?.Invoke();
            Destroy(gameObject);
        }

    }
}