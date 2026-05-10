using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Sphere"))
{
            Debug.Log("The asteroid has hit the earth!");
        }
    }
}
