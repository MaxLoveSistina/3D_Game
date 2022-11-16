using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Nextinnewlvl : MonoBehaviour
{
    public string sceneName;
    public void OnCollisionEnter (Collision collision)
    {
        if(collision. gameObject.tag == "Player")
        {
            SceneManager.LoadScene(sceneName);
        }
    }
    public void OnTriggerEnter (Collider collision)
    {
        if(collision .gameObject.tag == "Player")
        {
            SceneManager.LoadScene(sceneName);
        }
    }

}
