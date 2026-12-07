using UnityEngine;
using UnityEngine.InputSystem;

public class PauseScreen : MonoBehaviour
{
    [SerializeField] private GameObject pauseCanvas;
    public GameObject PauseCanvas => pauseCanvas;
    private bool canPause = false;
    public bool CanPause { set { canPause = value; } }
    bool isPaused = false;
    [SerializeField] private InputActionReference pauseAction;

    // Update is called once per frame
    void Update()
    {
        // Old Input Manager version:
        // if (Input.GetButtonDown("Cancel") && canPause)s

        if (pauseAction != null && pauseAction.action.WasPressedThisFrame() && canPause)
        {
            //toggle pause (pass in the opposite of isPaused)
            Pause(!isPaused);
        }
    }
    void Pause(bool pause)
    {
        isPaused = pause;
        pauseCanvas.SetActive(isPaused);
        //freeze time
        Time.timeScale = isPaused ? 0 : 1;
    }

    public void MainMenu()
    {
        GameManager.Instance.PlayerRespawn();
        GameManager.Instance.MainMenu();
        Pause(!isPaused);
    }
}