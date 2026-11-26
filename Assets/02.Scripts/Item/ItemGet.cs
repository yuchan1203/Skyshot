using UnityEngine;
using UnityEngine.Serialization;
public class ItemGet : MonoBehaviour
{
    [SerializeField] private GameObject _getItemPrefab;
    // 필드 이름 변경(Type -> _type) 전에 저장된 프리팹 데이터를 유지하기 위한 연결
    [FormerlySerializedAs("Type")][SerializeField] private ItemType _type;
    [FormerlySerializedAs("Value")][SerializeField] private float _value;
    public ItemType Type => _type;
    public float Value => _value;
    private Player _player;
    private PlayerAttack _playerAttack;
    private PlayerSpeedControl _playerSpeedControl;
    // 같은 물리 단계에서 콜백이 여러 번 들어와도 보상이 중복 지급되지 않게 하는 플래그
    private bool _isCollected;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isCollected) return;
        if (_player == null) _player = other.GetComponentInParent<Player>();
        if (_player == null) return;
        // 플레이어가 확인된 뒤에만 획득 처리 상태로 바꾼다(플레이어가 아닌 콜라이더는 무시).
        _isCollected = true;
        switch (_type)
        {
            case ItemType.PlayerHeal:
                _player.Heal((int)_value);
                break;
            case ItemType.MoveSpeedUp:
                if (_playerSpeedControl == null) _playerSpeedControl = other.GetComponentInParent<PlayerSpeedControl>();
                _playerSpeedControl?.SpeedUp(_value);
                break;
            case ItemType.FireRateUp:
                if (_playerAttack == null) _playerAttack = other.GetComponentInParent<PlayerAttack>();
                _playerAttack?.CoolDownUpgrade(_value);
                break;
            case ItemType.BulletDamageUp:
                if (_playerAttack == null) _playerAttack = other.GetComponentInParent<PlayerAttack>();
                _playerAttack?.AddBulletDamage(_value);
                break;
            case ItemType.GetBomb:
                if (_playerAttack == null) _playerAttack = other.GetComponentInParent<PlayerAttack>();
                _playerAttack?.GetBomb((int)_value > 0 ? (int)_value : 1);
                break;
            case ItemType.GetCoin:
                _player.AddCoin((int)_value > 0 ? (int)_value : 1);
                break;
        }
        if (_getItemPrefab != null)
        {
            Instantiate(_getItemPrefab, transform.position, Quaternion.identity);
        }
        AudioManager.Instance?.PlayGetItemSound();
        Destroy(gameObject);
    }
}