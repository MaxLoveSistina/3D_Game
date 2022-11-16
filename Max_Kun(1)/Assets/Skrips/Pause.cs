using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    private static bool pause = false;

    public GameObject panel;
    public Button resumeButton;

    void Start()
    {
        panel.transform.SetAsLastSibling();
        pauseoff();
        resumeButton.onClick.AddListener(resume);

    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape))
        {
            if (pause) pauseoff();
            else pauseOn();
        }
    }
    void pauseoff()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        panel.SetActive(false);
        Time.timeScale = 1;
        pause = false;
        foreach (GameObject ob in FindObjectsOfType<GameObject>())
        {
            if (ob.GetComponent<AudioSource>())
                ob.GetComponent<AudioSource>().mute = false;
        }
    }
    void pauseOn()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        panel.SetActive(true);
        Time.timeScale = 0;
        pause = true;
        foreach (GameObject ob in FindObjectsOfType<GameObject>())
        {
            if(ob!=panel&&ob.GetComponent<AudioSource>())
                ob.GetComponent<AudioSource>().mute = true;
        }
    }
    
public void resume()
    {
        pauseoff();
    }
    public static bool isPaused()
    {
        return pause;
    }

}
