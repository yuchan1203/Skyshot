using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UI_UpgradeButton : MonoBehaviour
{
    private const float DamageStep = 0.5f;
    private const float AttackSpeedStep = 0.02f;
    private const float MoveSpeedStep = 0.5f;
    private const float UnavailableGraphicAlpha = 0.6f;

    [Header("업그레이드 설정")]
    [SerializeField] private UpgradeType _upgradeType = UpgradeType.AttackDamage;
    [SerializeField] private int _coinCost = 1;
    [Header("UI 텍스트 참조 (미할당 시 자식 오브젝트에서 자동 탐색)")]
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _valueText;
    [SerializeField] private TextMeshProUGUI _scoreCostText;
    private Button _button;
    private Graphic _buttonGraphic;
    private Color _normalGraphicColor;
    private Color _normalCostTextColor;
    private Player _player;
    private PlayerAttack _playerAttack;
    private PlayerSpeedControl _playerSpeedControl;
    private UI_ButtonClickSuccess _uiButtonClickSuccess;
    private UI_ButtonClickFail _uiButtonClickFail;
    private bool _hasCachedUIState;
    private bool _lastHasPlayer;
    private bool _lastHasPlayerAttack;
    private bool _lastHasPlayerSpeedControl;
    private bool _lastIsDamageMaxed;
    private bool _lastIsFireRateMaxed;
    private bool _lastIsSpeedMaxed;
    private int _lastCoinCount;
    private float _lastDamageBonus;
    private float _lastCoolDownTime;
    private float _lastPlayerSpeed;

    private void Awake()
    {
        _button = GetComponent<Button>();
        if (_button != null)
        {
            _button.onClick.AddListener(OnClickUpgrade);
        }
        _buttonGraphic = _button != null && _button.targetGraphic != null
            ? _button.targetGraphic
            : GetComponent<Graphic>();
        if (_buttonGraphic != null)
        {
            _normalGraphicColor = _buttonGraphic.color;
        }
        _uiButtonClickSuccess = GetComponent<UI_ButtonClickSuccess>();
        _uiButtonClickFail = GetComponent<UI_ButtonClickFail>();
        if (_titleText == null)
        {
            _titleText = transform.Find("TitleText")?.GetComponent<TextMeshProUGUI>();
        }
        if (_valueText == null)
        {
            _valueText = transform.Find("ValueText")?.GetComponent<TextMeshProUGUI>();
        }
        if (_scoreCostText == null)
        {
            _scoreCostText = transform.Find("ScoreCostText")?.GetComponent<TextMeshProUGUI>();
        }
        if (_scoreCostText != null)
        {
            _normalCostTextColor = _scoreCostText.color;
        }
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnClickUpgrade);
        }
    }

    private void Start()
    {
        InitPlayerReferences();
        UpdateUI();
    }

    private void Update()
    {
        RefreshUIIfStateChanged();
    }

    private void InitPlayerReferences()
    {
        if (_player == null)
        {
            _player = FindFirstObjectByType<Player>();
        }
        if (_player != null)
        {
            if (_playerAttack == null)
            {
                _playerAttack = _player.GetComponent<PlayerAttack>();
            }
            if (_playerSpeedControl == null)
            {
                _playerSpeedControl = _player.GetComponent<PlayerSpeedControl>();
            }
        }
    }

    public void OnClickUpgrade()
    {
        InitPlayerReferences();
        AudioManager.Instance?.PlayUIButtonClicked();

        bool hasPlayer = _player != null;
        bool isDamageMaxed = _playerAttack != null && _playerAttack.IsDamageMaxed;
        bool isFireRateMaxed = _playerAttack != null && _playerAttack.IsFireRateMaxed;
        bool isSpeedMaxed = _playerSpeedControl != null && _playerSpeedControl.IsSpeedMaxed;
        if (!HasRequiredReferences(hasPlayer) || IsUpgradeMaxed(isDamageMaxed, isFireRateMaxed, isSpeedMaxed))
        {
            _uiButtonClickFail?.PlayFailAnimation();
            UpdateUI();
            return;
        }

        if (!_player.UseCoin(_coinCost))
        {
            Debug.Log("[UI_UpgradeButton] 코인이 부족합니다.");
            _uiButtonClickFail?.PlayFailAnimation();
            UpdateUI();
            return;
        }

        switch (_upgradeType)
        {
            case UpgradeType.AttackDamage:
                _playerAttack.AddBulletDamage(DamageStep);
                break;
            case UpgradeType.AttackSpeed:
                _playerAttack.CoolDownUpgrade(AttackSpeedStep);
                break;
            case UpgradeType.MoveSpeed:
                _playerSpeedControl.SpeedUp(MoveSpeedStep);
                break;
            case UpgradeType.All:
                if (!isDamageMaxed) _playerAttack.AddBulletDamage(DamageStep);
                if (!isFireRateMaxed) _playerAttack.CoolDownUpgrade(AttackSpeedStep);
                if (!isSpeedMaxed) _playerSpeedControl.SpeedUp(MoveSpeedStep);
                break;
        }

        _uiButtonClickSuccess?.PlaySuccessAnimation();
        UpdateUI();
    }

    public void UpdateUI()
    {
        InitPlayerReferences();
        RefreshUIIfStateChanged();
    }

    private bool HasRequiredReferences(bool hasPlayer)
    {
        if (!hasPlayer) return false;

        switch (_upgradeType)
        {
            case UpgradeType.AttackDamage:
            case UpgradeType.AttackSpeed:
                return _playerAttack != null;
            case UpgradeType.MoveSpeed:
                return _playerSpeedControl != null;
            case UpgradeType.All:
                return _playerAttack != null && _playerSpeedControl != null;
            default:
                return false;
        }
    }

    private bool IsUpgradeMaxed(bool isDamageMaxed, bool isFireRateMaxed, bool isSpeedMaxed)
    {
        switch (_upgradeType)
        {
            case UpgradeType.AttackDamage:
                return isDamageMaxed;
            case UpgradeType.AttackSpeed:
                return isFireRateMaxed;
            case UpgradeType.MoveSpeed:
                return isSpeedMaxed;
            case UpgradeType.All:
                return isDamageMaxed && isFireRateMaxed && isSpeedMaxed;
            default:
                return true;
        }
    }

    private void RefreshUIIfStateChanged()
    {
        bool hasPlayer = _player != null;
        bool hasPlayerAttack = _playerAttack != null;
        bool hasPlayerSpeedControl = _playerSpeedControl != null;
        int coinCount = hasPlayer ? _player.Coin : 0;
        float damageBonus = hasPlayerAttack ? _playerAttack.BulletDamageUP : 0f;
        float coolDownTime = hasPlayerAttack ? _playerAttack.CoolDownTime : 0f;
        float playerSpeed = hasPlayerSpeedControl ? _playerSpeedControl.PlayerSpeed : 0f;
        bool isDamageMaxed = hasPlayerAttack && _playerAttack.IsDamageMaxed;
        bool isFireRateMaxed = hasPlayerAttack && _playerAttack.IsFireRateMaxed;
        bool isSpeedMaxed = hasPlayerSpeedControl && _playerSpeedControl.IsSpeedMaxed;

        if (_hasCachedUIState
            && hasPlayer == _lastHasPlayer
            && hasPlayerAttack == _lastHasPlayerAttack
            && hasPlayerSpeedControl == _lastHasPlayerSpeedControl
            && coinCount == _lastCoinCount
            && damageBonus == _lastDamageBonus
            && coolDownTime == _lastCoolDownTime
            && playerSpeed == _lastPlayerSpeed
            && isDamageMaxed == _lastIsDamageMaxed
            && isFireRateMaxed == _lastIsFireRateMaxed
            && isSpeedMaxed == _lastIsSpeedMaxed)
        {
            return;
        }

        _hasCachedUIState = true;
        _lastHasPlayer = hasPlayer;
        _lastHasPlayerAttack = hasPlayerAttack;
        _lastHasPlayerSpeedControl = hasPlayerSpeedControl;
        _lastCoinCount = coinCount;
        _lastDamageBonus = damageBonus;
        _lastCoolDownTime = coolDownTime;
        _lastPlayerSpeed = playerSpeed;
        _lastIsDamageMaxed = isDamageMaxed;
        _lastIsFireRateMaxed = isFireRateMaxed;
        _lastIsSpeedMaxed = isSpeedMaxed;

        bool hasRequiredReferences = HasRequiredReferences(hasPlayer);
        bool isMaxed = IsUpgradeMaxed(isDamageMaxed, isFireRateMaxed, isSpeedMaxed);
        bool hasInsufficientCoins = !isMaxed && hasPlayer && coinCount < _coinCost;

        UpdateTitle();
        UpdateValue(hasPlayerAttack, hasPlayerSpeedControl, damageBonus, coolDownTime, playerSpeed, isMaxed);

        if (_scoreCostText != null)
        {
            _scoreCostText.text = $"{_coinCost} 코인";
            _scoreCostText.color = hasInsufficientCoins ? Color.red : _normalCostTextColor;
        }
        if (_buttonGraphic != null)
        {
            Color graphicColor = _normalGraphicColor;
            if (!hasRequiredReferences || isMaxed || hasInsufficientCoins)
            {
                graphicColor.a = UnavailableGraphicAlpha;
            }
            _buttonGraphic.color = graphicColor;
        }
    }

    private void UpdateTitle()
    {
        if (_titleText == null) return;

        switch (_upgradeType)
        {
            case UpgradeType.AttackDamage:
                _titleText.text = "공격력";
                break;
            case UpgradeType.AttackSpeed:
                _titleText.text = "공격속도";
                break;
            case UpgradeType.MoveSpeed:
                _titleText.text = "이동속도";
                break;
            case UpgradeType.All:
                _titleText.text = "전체 강화";
                break;
        }
    }

    private void UpdateValue(bool hasPlayerAttack, bool hasPlayerSpeedControl, float damageBonus, float coolDownTime, float playerSpeed, bool isMaxed)
    {
        if (_valueText == null) return;
        if (isMaxed)
        {
            _valueText.text = "MAX";
            return;
        }

        switch (_upgradeType)
        {
            case UpgradeType.AttackDamage:
                _valueText.text = hasPlayerAttack
                    ? $"+{damageBonus:F1} -> +{damageBonus + DamageStep:F1}"
                    : "—";
                break;
            case UpgradeType.AttackSpeed:
                _valueText.text = hasPlayerAttack
                    ? $"{coolDownTime:F2}s -> {Mathf.Max(PlayerAttack.MinCoolDown, coolDownTime - AttackSpeedStep):F2}s"
                    : "—";
                break;
            case UpgradeType.MoveSpeed:
                _valueText.text = hasPlayerSpeedControl
                    ? $"{playerSpeed:F1} -> {Mathf.Min(PlayerSpeedControl.MaxSpeed, playerSpeed + MoveSpeedStep):F1}"
                    : "—";
                break;
            case UpgradeType.All:
                _valueText.text = "전 능력 강화";
                break;
        }
    }
}
