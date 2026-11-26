using UnityEngine;
using TMPro;
public class ScoreUI : MonoBehaviour
{
    private static ScoreUI _instance;
    public static ScoreUI Instance => _instance;
    [SerializeField] private TextMeshProUGUI _timeText;
    [SerializeField] private TextMeshProUGUI _bombText;
    [SerializeField] private TextMeshProUGUI _coinText;
    private float _playTime;
    private Player _player;
    private PlayerAttack _playerAttack;
    private int _lastDisplayedTime = -1;
    private int _lastDisplayedBombCount = -1;
    private int _lastDisplayedCoinCount = -1;
    private int _bombCount;
    private int _coinCount;
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }
    private void Start()
    {
        _player = FindFirstObjectByType<Player>();
        if (_player != null)
        {
            _playerAttack = _player.GetComponent<PlayerAttack>();
        }
        UpdateUI();
    }
    private void Update()
    {
        _playTime += Time.deltaTime;
        UpdateUI();
    }
    private void UpdateUI()
    {
        if (_playerAttack != null)
        {
            _bombCount = _playerAttack.Bomb;
        }
        if (_player != null)
        {
            _coinCount = _player.Coin;
        }

        int elapsedSeconds = (int)_playTime;
        if (_timeText != null && elapsedSeconds != _lastDisplayedTime)
        {
            _timeText.text = $"시간: {elapsedSeconds}s";
            _lastDisplayedTime = elapsedSeconds;
        }
        if (_bombText != null && _bombCount != _lastDisplayedBombCount)
        {
            _bombText.text = $"폭탄: {_bombCount}개";
            _lastDisplayedBombCount = _bombCount;
        }
        if (_coinText != null && _coinCount != _lastDisplayedCoinCount)
        {
            _coinText.text = $"코인: {_coinCount}개";
            _lastDisplayedCoinCount = _coinCount;
        }
    }
}