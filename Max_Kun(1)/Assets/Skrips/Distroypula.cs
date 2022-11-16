using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Distroypula : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        collisionProcess();
    }
    void collisionProcess() 
    { 
    Destroy(gameObject);
    }
}
