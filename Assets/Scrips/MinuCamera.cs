using UnityEngine;
using UnityEngine.EventSystems;
using Unity.Cinemachine;

public class MinuCamera : MonoBehaviour
{
    [Header("Cameras")]
    public CinemachineCamera menuCamera;
    public CinemachineCamera gameCamera;

    [Header("Priority")]
    public int menuPriority = 20;
    public int gamePriority = 10;

    [Header("Blend Settings")]
    public float blendDuration = 0.9f; 

    [Header("Start UI")]
    public GameObject startMenuUI;
    public bool lockCursorOnPlay = true;

    [Header("Score UI")]
    public GameObject scoreUI;

    private CinemachineBrain cinemachineBrain;


    void Start()
    {
          if (EventSystem.current == null)
        {
            var eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }
        // Menu camera starts active
        if (menuCamera != null) menuCamera.Priority = menuPriority;
        if (gameCamera != null) gameCamera.Priority = gamePriority;

        // Show menu UI
        if (startMenuUI != null)
            startMenuUI.SetActive(true);

        if (scoreUI != null)
            scoreUI.SetActive(false);


        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;


        Time.timeScale = 0f;
    }



     public void StartGame()
    {
        if (menuCamera != null)
        {
            menuCamera.Priority = gamePriority;
        }

        if (gameCamera != null)
        {
            gameCamera.Priority = menuPriority;
        }

        if (startMenuUI != null)
        {
            startMenuUI.SetActive(false);
        }
        if (scoreUI != null)
        {
            scoreUI.SetActive(true);
        }

        Time.timeScale = 1f;

        if (lockCursorOnPlay)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}