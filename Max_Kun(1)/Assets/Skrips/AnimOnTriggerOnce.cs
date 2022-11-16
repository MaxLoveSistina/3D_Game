using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimOnTriggerOnce : MonoBehaviour
{
    public GameObject animObject;
    public string animationName;
    Animator animator;
    bool first = true;
    private void Start()
    {
        animator = animObject.GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (first && collision.gameObject.tag == "Player")
        {
            animator.Play(animationName);
            first = false;
        }
    }
}


