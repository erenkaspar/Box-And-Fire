using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{

    [SerializeField] TMP_Text highscore;

    void Start()
    {
        if (highscore == null)
            return;
        highscore.text = PlayerPrefs.GetInt("highScore", 0).ToString();
    }

    public void LoadMenu(String sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void ExitGame()
    {
        Application.Quit();
    }


}
