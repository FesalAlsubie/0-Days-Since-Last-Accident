using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Menus")]
    public GameObject pauseMenuUI;
    public GameObject dieMenuUI;

    [Header("References")]
    public PlayerController playerController;

    public static bool isPaused = false;

    void Awake()
    {
        Time.timeScale = 1f;
        isPaused = false;
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (dieMenuUI != null) dieMenuUI.SetActive(false);
    }

    void Update()
    {
        if (playerController != null && playerController.GameOver && !isPaused)
        {PlayerDied();}

        if (Input.GetKeyDown(KeyCode.Escape) && !playerController.GameOver)
        {if (isPaused) Resume();
        else Pause();}
    }

    public void Pause()
    {   pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true; 
        isPaused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {   pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false; 
        isPaused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

 

    public void PlayerDied()
    {   if (dieMenuUI.activeSelf) return;
        dieMenuUI.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    public void Restart()
    {   Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);}


    public void QuitGame()
    {Application.Quit();}
}