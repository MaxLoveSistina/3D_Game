using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class ButtonToScene : MonoBehaviour
{
    public string sceneName;
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(ChangeScene);

    }
    void ChangeScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
