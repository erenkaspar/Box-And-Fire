using UnityEngine;
using UnityEngine.InputSystem;

public class ManueManagerInGame : MonoBehaviour
{

    [SerializeField] GameObject pauseMenu;

    public void PauseButton()
    {
        StopStart();
        pauseMenu.SetActive(false);
    }

    void OnPause(InputValue value)
    {
        if (value.isPressed)
        {
            StopStart();
            if (pauseMenu.activeSelf)
            {
                pauseMenu.SetActive(false);
            }
            else
            {
                pauseMenu.SetActive(true);
            }
        }
    }
    
    void StopStart()
    {
        if (Time.timeScale == 0f)
        {
            Time.timeScale = 1f;
        }
        else if(Time.timeScale == 1f)
        {
            Time.timeScale = 0f;
        }
    }
}
