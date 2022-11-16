using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHP : MonoBehaviour
{
    public float timeToDestroy;
    public string deathAnimName;
    float hp = 100;
    bool alive = true;
    public void damage(float points)
    {
        if (hp > 0)
            hp = hp - points;
        if (hp <= 0 && alive)
        {
            hp = 0;
            alive = false;
            Destroy(gameObject, timeToDestroy);
            GetComponent<has>().enabled = false;
            GetComponent<Collider>().material = null;
            foreach (Collider collider in GetComponentsInChildren<Collider>())
            {
                collider.enabled = false;
            }
            GetComponent<Collider>().enabled = true;
            GetComponent<Animator>().Play(deathAnimName);
            GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
        }
    }
}
