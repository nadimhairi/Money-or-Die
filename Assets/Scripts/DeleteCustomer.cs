using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleteCustomer : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Customer"))
        {
            Destroy(collision.gameObject);
        }
    }
}
