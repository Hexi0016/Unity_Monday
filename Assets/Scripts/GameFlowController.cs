using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class GameFlowController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private GameObject levelUpPanel;
    [SerializeField] private Text resultText;
    [SerializeField] private string titleScene = "Title";

    private bool manuallyPaused;
    private float elapsed;

    private void Start()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        if (gameManager == null || pausePanel == null || resultPanel == null || levelUpPanel == null)
        {
            Debug.LogError("遊戲流程缺少必要的面板或 GameManager。", this);
            enabled = false;
            return;
        }
        pausePanel.SetActive(false);
        resultPanel.SetActive(false);
        gameManager.GameOverStarted += ShowResult;
        if (gameManager.IsGameOver) ShowResult();
    }

    private void Update()
    {
        if (gameManager.IsGameOver) return;
        elapsed += Time.deltaTime;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (manuallyPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        if (gameManager.IsGameOver || manuallyPaused || levelUpPanel.activeInHierarchy || Time.timeScale <= 0f) return;
        manuallyPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (!manuallyPaused || gameManager.IsGameOver || levelUpPanel.activeInHierarchy) return;
        manuallyPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void ShowResult()
    {
        manuallyPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 0f;
        if (resultText != null)
            resultText.text = $"存活時間：{Mathf.FloorToInt(elapsed)} 秒\n擊殺數：{gameManager.KillCount}";
        resultPanel.SetActive(true);
    }

    public void Restart()
    {
        if (!gameManager.IsGameOver && !manuallyPaused) return;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToTitle()
    {
        if (!Application.CanStreamedLevelBeLoaded(titleScene))
        {
            Debug.LogError("請確認標題場景已納入 Build Profiles。", this);
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene(titleScene);
    }

    private void OnDestroy()
    {
        if (gameManager != null) gameManager.GameOverStarted -= ShowResult;
    }
}
