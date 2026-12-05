using UnityEngine;
using UnityEngine.UI;

public class MenuManager: MonoBehaviour
{
    [SerializeField] Button continueBttn;

    private void OnEnable()
    {
        continueBttn.interactable = FileHandler.SavePresent;
    }

    public void StartGame()
    {
        GameManager.Instance.StartGame();
    }

    public void ContinueGame()
    {
        GameManager.Instance.Continue();
    }

    public void Options()
    {

    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_STANDALONE
        Application.Quit();
#endif
    }
}
