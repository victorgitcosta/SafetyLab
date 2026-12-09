using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public enum ObjectiveType
{
    Socket,
    Puddle,
    Button,
    Collectible
}

[System.Serializable]
public class ObjectiveGoal
{
    public ObjectiveType type;
    public int requiredCount = 1;
    [HideInInspector] public int currentCount = 0;

    public bool IsComplete => currentCount >= requiredCount;
}

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private float timeLimit = 60f;
    [SerializeField] private string resultsSceneName = "ResultsScene";
    [SerializeField]
    private List<ObjectiveGoal> goals = new()
    {
        new ObjectiveGoal { type = ObjectiveType.Socket, requiredCount = 2 },
        new ObjectiveGoal { type = ObjectiveType.Puddle, requiredCount = 1 },
        new ObjectiveGoal { type = ObjectiveType.Button, requiredCount = 1 },
        new ObjectiveGoal { type = ObjectiveType.Collectible, requiredCount = 3 }
    };

    [Header("VR UI")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    private float currentTime;
    private bool isGameOver;

    private void Awake() => Instance = this;

    private void Start()
    {
        currentTime = timeLimit;
        if (winPanel) winPanel.SetActive(false);
        if (losePanel) losePanel.SetActive(false);
    }

    private void Update()
    {
        if (isGameOver) return;

        currentTime -= Time.deltaTime;
        if (timerText)
            timerText.text = $"{Mathf.FloorToInt(currentTime / 60f):00}:{Mathf.FloorToInt(currentTime % 60f):00}";

        if (currentTime <= 0f)
            EndGame(false);
    }

    public void AddProgress(ObjectiveType type)
    {
        if (isGameOver) return;

        ObjectiveGoal goal = goals.Find(g => g.type == type);
        if (goal == null) return;

        goal.currentCount++;
        CheckWin();
    }

    public void RemoveProgress(ObjectiveType type)
    {
        if (isGameOver) return;

        ObjectiveGoal goal = goals.Find(g => g.type == type);
        if (goal != null)
            goal.currentCount = Mathf.Max(0, goal.currentCount - 1);
    }

    private void CheckWin()
    {
        if (goals.TrueForAll(g => g.IsComplete))
            EndGame(true);
    }

    private void EndGame(bool won)
    {
        isGameOver = true;
        if (won && winPanel) winPanel.SetActive(true);
        if (!won && losePanel) losePanel.SetActive(true);
    }

    public void GoToResultsScene() => SceneManager.LoadScene(resultsSceneName);
    public void RetryScene() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}