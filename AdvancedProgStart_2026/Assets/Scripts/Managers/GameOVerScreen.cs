using UnityEngine;

public class GameOVerScreen : MonoBehaviour
{
    public void PlayAgain()
    {
        GameManager.Instance.PlayerRespawn();
        gameObject.SetActive(false);
    }

    public void Return()
    {
        GameManager.Instance.MainMenu();
        gameObject.SetActive(false);
    }
}
