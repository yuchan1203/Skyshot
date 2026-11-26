using UnityEngine;
using TMPro;
public class ScoreManager : MonoBehaviour
{
    private const string BestScoreKey = "Skyshot.BestScore";
    public static ScoreManager Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI _bestScoreTextUI;
    [SerializeField] private TextMeshProUGUI _currentScoreTextUI;
    [SerializeField] private int _scorePerKill = 100;
    private int _bestScore = 0;
    private int _currentScore = 0;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        _bestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
        UpdateUI();
    }
    public void AddScore(int score)
    {
        _currentScore += score;
        if (_currentScore > _bestScore)
        {
            _bestScore = _currentScore;
            PlayerPrefs.SetInt(BestScoreKey, _bestScore);
            PlayerPrefs.Save();
        }
        UpdateUI();
    }
    public void AddKillScore()
    {
        AddScore(_scorePerKill);
    }
    private void UpdateUI()
    {
        if (_bestScoreTextUI != null) _bestScoreTextUI.text = $"최고 점수: {_bestScore}점";
        if (_currentScoreTextUI != null) _currentScoreTextUI.text = $"점수: {_currentScore}점";
    }
}