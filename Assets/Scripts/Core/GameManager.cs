using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("State")]
    [SerializeField] private int totalPockets = 3;
    [SerializeField] private DoorController finalDoor;

    [Header("Void Fall (win trigger)")]
    [Tooltip("Drag the player's Transform here.")]
    [SerializeField] private Transform player;

    [Tooltip("Player Y at or below this value counts as fallen into the void.")]
    [SerializeField] private float voidYThreshold = -20f;

    [Header("Ending")]
    [Tooltip("Seconds to wait after falling into the void before loading the ending scene.")]
    [SerializeField] private float loadDelay = 1.5f;

    [SerializeField] private string endingSceneName = "EndingCutScene";

    public int insertedPockets = 0;
    public event Action OnGameCompleted;

    private bool isCompleted = false;

    public enum PocketLevel
    {
        LevelOne = 1,
        LevelTwo = 2,
        LevelThree = 3
    }

    public event Action<PocketLevel> OnPocketInserted;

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
            Debug.LogError("GameManager: Assign the final door.", this);
        if (player == null)
            Debug.LogError("GameManager: Assign the player Transform.", this);
    }

    void Update()
    {
        TryCompleteGame();
    }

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
        // Must be unfinished
        if (isCompleted) return;

        // All pockets inserted
        if (insertedPockets < totalPockets) return;

        // Door unlocked
        if (finalDoor == null || !finalDoor.IsUnlocked) return;

        // Player has fallen into the void
        if (player == null || player.position.y > voidYThreshold) return;

        // All three conditions met — WIN
        isCompleted = true;
        OnGameCompleted?.Invoke();

        StartCoroutine(LoadEndingAfterDelay());
    }

    private IEnumerator LoadEndingAfterDelay()
    {
        yield return new WaitForSecondsRealtime(loadDelay);
        ReloadScene();
    }

    public void ReloadScene()
    {
        Debug.Log("Loading ending scene");
        SceneManager.LoadScene(endingSceneName);
    }
}