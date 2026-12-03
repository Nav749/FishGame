using System;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region Singleton
    private static GameManager instance;

    public static GameManager Instance
    {
        get
        {
            if (!instance)
                instance = FindFirstObjectByType<GameManager>();
            if (!instance)
                throw new System.Exception("No Game Manager Here");

            return instance;
        }
    }

    private void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if(instance != this)
        {
            Destroy(gameObject);
        }
    }

    #endregion

    [SerializeField] private GameObject manFisherGO;
    public GameObject ManFisherGo => manFisherGO;

    private PlayerBody manFisher;
    public PlayerBody ManFisher => manFisher;

    [SerializeField] private string[] levelNames;
    [SerializeField] private string mainMenu;

    public LoadScreen loadScreen;
    public GameOVerScreen gameOverScreen;
    [SerializeField] GameObject vicScreen;
    [SerializeField] AudioClip vicSong;
    [SerializeField] PauseScreen pauseScreen;

    private void Start()
    {
        manFisher = manFisherGO.GetComponent<PlayerBody>();

        MainMenu();
    }

    public void LevelComplete()
    {
        GameEvents.RaiseGameReset();
        pauseScreen.CanPause = false;

        LoadingManager.currentLevel++;
        if (LoadingManager.currentLevel < levelNames.Length)
        {
            StartCoroutine(LoadingManager.LoadLevel(levelNames[LoadingManager.currentLevel]));
            pauseScreen.CanPause = true;
        }
        else
        {
            vicScreen.SetActive(true);
            manFisherGO.SetActive(false);
            AudioManager.Instance.LoadLevelComplete(vicSong);
        }
    }

    public void PlayerDeath()
    {
        gameOverScreen.gameObject.SetActive(true);
        pauseScreen.CanPause = false;
    }

    public void StartGame()
    {
        StartCoroutine(LoadingManager.LoadLevel(levelNames[0]));
    }

    public void MainMenu()
    {
        StartCoroutine(LoadingManager.LoadLevel(mainMenu));
        manFisher.GameReset();

        pauseScreen.CanPause = false;
    }

    public void PlayerRespawn()
    {
        manFisherGO.transform.position = Vector3.zero;
        manFisher.transform.rotation = Quaternion.identity;
        GameEvents.RaiseGameReset();

        pauseScreen.CanPause = true;
    }
}
