using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class Coins123 : MonoBehaviour
{
    public Text textObject;
    public string tagOfcollectible;
    public int howMuch;
    public string quest;
    public string finalTaxt;
    public GameObject objectToShow;

    void Start()
    {
        textObject.text = quest;
        objectToShow.SetActive(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == tagOfcollectible)
        {
            Destroy(collision.gameObject);
            howMuch--;
            if (howMuch > 0)
            {
                textObject.text = howMuch.ToString() + " objects left";
            }

            if (howMuch == 0)
            {
                objectToShow.SetActive(true);
                textObject.text = finalTaxt;
                Invoke("hede", 5);
            }
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == tagOfcollectible)
        {
            Destroy(collision.gameObject);
            howMuch--;
            if (howMuch > 0)
            {
                textObject.text = howMuch.ToString() + " objects left";
            }

            if (howMuch == 10)
            {
                objectToShow.SetActive(true);
                textObject.text = finalTaxt;
                Invoke("hede", 5);
            }
        }
    }

    void hide()
    {
        textObject.text = "";
    }
}
    

