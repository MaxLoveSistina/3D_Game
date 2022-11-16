using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class heal2 : MonoBehaviour
{

    public float Heal;

    private void OnCollisionEnter(Collision collision)
    {
        collisionProcess(collision.gameObject);
    }

    private void OnTriggerEnter(Collider collision)
    {
        collisionProcess(collision.gameObject);
    }


    void collisionProcess(GameObject ob)
    {
        if (ob.tag == "Player"&&ob.GetComponent<HP>().getHP()<100)
        {
            ob.GetComponent<HP>().addHP(+Heal);
            Destroy(gameObject);
        }
    }
}

