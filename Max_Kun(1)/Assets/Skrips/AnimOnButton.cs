using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class AnimOnButton : MonoBehaviour
{
    public GameObject animObject;
    public string animationName;
    public KeyCode key;
    public Text text;
    Animator animator;
    bool isInCollision = false;

    private void Start()
    {
        animator = animObject.GetComponent<Animator>();
    }

    private void Update()
    {
        if (isInCollision)
        {
            if (animator.GetCurrentAnimatorStateInfo(0).IsName(animationName))
                text.text = "";
            else
            {
                text.text = key.ToString();
                if (Input.GetKeyDown(key))
                    animator.Play(animationName);
            }
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "Player")
            isInCollision = true;
    }
    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            text.text = "";
            isInCollision = false;
        }
    }
}


