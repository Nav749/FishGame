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
    [SerializeField] AudioClip mainMenuMusic;
    [SerializeField] AudioSource gameOverSFX;
    public PauseScreen pauseScreen;

    private void Start()
    {
        manFisher = manFisherGO.GetComponent<PlayerBody>();
        LoadingManager.saveData = FileHandler.Load();
        MainMenu();
    }

    public void LevelComplete()
    {
        GameEvents.RaiseGameReset();
        pauseScreen.CanPause = false;

        LoadingManager.saveData.currentLevel++;
        if (LoadingManager.saveData.currentLevel < levelNames.Length)
        {
            FileHandler.Save(LoadingManager.saveData);
            StartCoroutine(LoadingManager.LoadLevel(levelNames[LoadingManager.saveData.currentLevel]));
            pauseScreen.CanPause = true;
        }
        else
        {
            vicScreen.SetActive(true);
            manFisherGO.SetActive(false);
            AudioManager.Instance.LoadLevelComplete(vicSong);
            FileHandler.ClearSaveData();
        }
    }

    public void PlayerDeath()
    {
        gameOverScreen.gameObject.SetActive(true);
        gameOverSFX.Play();
        pauseScreen.CanPause = false;
    }

    public void StartGame()
    {
        FileHandler.ClearSaveData();
        LoadingManager.saveData.currentLevel = 0;

        StartCoroutine(LoadingManager.LoadLevel(levelNames[LoadingManager.saveData.currentLevel]));
        pauseScreen.CanPause = true;
    }

    public void Continue()
    {
        StartCoroutine(LoadingManager.LoadLevel(levelNames[LoadingManager.saveData.currentLevel]));
        pauseScreen.CanPause = true;
    }

    public void MainMenu()
    {
        StartCoroutine(LoadingManager.LoadLevel(mainMenu));
        AudioManager.Instance.LoadLevelComplete(mainMenuMusic);
        manFisher.GameReset();
        manFisherGO.SetActive(false);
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
