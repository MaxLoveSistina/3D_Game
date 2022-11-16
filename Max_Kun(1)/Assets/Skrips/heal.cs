using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class heal : MonoBehaviour
{

    public float Heal;
    public float healTimeOut;
    bool timeout = true;

    private void OnCollisionEnter(Collision collision)
    {
        collisionProcess(collision.gameObject);
    }
    private void OnCollisionStay(Collision collision)
    {
        collisionProcess(collision.gameObject);
    }
    private void OnTriggerEnter(Collider collision)
    {
        collisionProcess(collision.gameObject);
    }
    private void OnTriggerStay(Collider collision)
    {
        collisionProcess(collision.gameObject);
    }

    void collisionProcess(GameObject ob)
    {
        if (ob.tag == "Player" && timeout)
        {
            timeout = false;
            Invoke("timeOut", healTimeOut);
            ob.GetComponent<HP>().addHP(+ Heal);
        }
    }

    void timeOut()
    {
        timeout = true;
    }
}

