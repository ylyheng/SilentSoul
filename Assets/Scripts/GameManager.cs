using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    

    [Header("State")]
    [SerializeField] private int totalPockets = 3;
    [SerializeField] private DoorController finalDoor;

    [SerializeField] private KeyCode interactKey = KeyCode.R;
    
    public int insertedPockets = 0;
    public event Action OnGameCompleted;

    private bool isCompleted = false;

    // 1. Define an enum for the pocket levels
    public enum PocketLevel
    {
        LevelOne = 1,
        LevelTwo = 2,
        LevelThree = 3
    }

    // 2. Single event that passes WHICH level was inserted
    public event Action<PocketLevel> OnPocketInserted;

    void Update()
    {
        TryCompleteGame();

        if (isCompleted && Input.GetKeyDown(interactKey))
        {
            ReloadScene();
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (finalDoor == null)
            Debug.LogError("GameManager: Assign the final door to check the win condition.", this);
    }

    // 3. Update the method to accept the level
    public void PocketInserted(PocketLevel level)
    {
        if (isCompleted) return;

        insertedPockets++;

        Debug.Log($"Pocket inserted: {level} ({insertedPockets}/{totalPockets})");

        OnPocketInserted?.Invoke(level);

        TryCompleteGame();
    }

    private void TryCompleteGame()
    {
        if (isCompleted || insertedPockets < totalPockets || finalDoor == null || !finalDoor.IsUnlocked)
            return;

        isCompleted = true;
        OnGameCompleted?.Invoke();
    }

    public void ReloadScene()
    {
        Debug.Log("reloaded scene");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}