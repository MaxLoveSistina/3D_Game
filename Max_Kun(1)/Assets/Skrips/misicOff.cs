using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class misicOff : MonoBehaviour
{
    public AudioSource audioSource;

    private void OnTriggerEnter(Collider collision)
    {
        collisionProcess(collision.gameObject);
    }


    void collisionProcess(GameObject ob)
    {
        if(ob.tag=="Player")
            audioSource.Stop();
    }
}
