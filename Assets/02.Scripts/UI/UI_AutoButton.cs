using UnityEngine;
using UnityEngine.UI;
public class UI_AutoButton : MonoBehaviour
{
    [SerializeField] private Sprite _onSprite;
    [SerializeField] private Sprite _offSprite;
    private Image _myImage;
    private PlayerAttack _playerAttack;
    private void Awake()
    {
        _myImage = GetComponent<Image>();
    }
    private void OnEnable()
    {
        RefreshPlayerReference();
        RefreshSprite();
    }
    private void OnDisable()
    {
        if (_playerAttack != null)
        {
            _playerAttack.AutoModeChanged -= HandleAutoModeChanged;
            _playerAttack = null;
        }
    }
    public void AutoToggle()
    {
        RefreshPlayerReference();
        if (_playerAttack == null) return;

        _playerAttack.ToggleAuto();
        AudioManager.Instance?.PlayUIButtonClicked();
    }
    private void RefreshPlayerReference()
    {
        Player player = FindFirstObjectByType<Player>();
        PlayerAttack playerAttack = player != null ? player.GetComponent<PlayerAttack>() : null;
        if (_playerAttack == playerAttack) return;

        if (_playerAttack != null)
        {
            _playerAttack.AutoModeChanged -= HandleAutoModeChanged;
        }
        _playerAttack = playerAttack;
        if (_playerAttack != null && isActiveAndEnabled)
        {
            _playerAttack.AutoModeChanged += HandleAutoModeChanged;
        }
        RefreshSprite();
    }
    private void HandleAutoModeChanged(bool autoMode)
    {
        if (_myImage != null) _myImage.sprite = autoMode ? _onSprite : _offSprite;
    }
    private void RefreshSprite()
    {
        if (_myImage != null)
        {
            _myImage.sprite = _playerAttack != null && _playerAttack.AutoFireMode ? _onSprite : _offSprite;
        }
    }
}