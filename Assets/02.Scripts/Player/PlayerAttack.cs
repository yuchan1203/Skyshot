using System;
using UnityEngine;

// 공격 입력(스페이스바, 공격 버튼)을 누르고 있는 동안 쿨다운마다 총알을 생성해서 발사시키는 스크립트 
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerAttack : MonoBehaviour
{
    public const float MinCoolDown = 0.05f;
    public const float MaxCoolDown = 1f;

    public event Action<bool> AutoModeChanged;

    private PlayerInputReader _inputReader;
    private PlayerMove _playerMove;
    private PlayerAutoMove _playerAutoMove;
    private Camera _mainCamera;

    // 더 이상 사용하지 않음 (씬 직렬화 보존용)
    [SerializeField] private GameObject[] _bulletPrefabs;
    //[SerializeField] private Transform[] _firePoints;
    //[SerializeField] private GameObject _bombPrefab;
    public Transform LeftFirePoint;
    public Transform RightFirePoint;
    public Transform SubLeftFirePoint;
    public Transform SubRightFirePoint;

    [SerializeField] private float _bulletDamageUP = 0f;
    [SerializeField] private float _maxBulletDamageUP = 10f;
    [SerializeField] private int _bombDamage = 50;

    private float _coolDownTime = 0.5f;
    private float _coolDown = 0f;
    private bool _isAutoMode = false;
    private int _bomb = 0;

    public int Bomb => _bomb;
    public float BulletDamageUP => _bulletDamageUP;
    public float CoolDownTime => _coolDownTime;
    public bool AutoFireMode => _isAutoMode;

    public bool IsFireRateMaxed => _coolDownTime <= MinCoolDown + 0.0001f;
    public bool IsDamageMaxed => _bulletDamageUP >= _maxBulletDamageUP;

    private void Awake()
    {
        _inputReader = GetComponent<PlayerInputReader>();
    }

    private void Start()
    {
        _mainCamera = Camera.main;
        _playerMove = GetComponent<PlayerMove>();
        _playerAutoMove = GetComponent<PlayerAutoMove>();

        if (_playerMove != null) _playerMove.enabled = !_isAutoMode;
        if (_playerAutoMove != null) _playerAutoMove.enabled = _isAutoMode;
    }

    public void SetAuto(bool auto)
    {
        if (_isAutoMode == auto) return;
        _isAutoMode = auto;

        if (_playerMove == null) _playerMove = GetComponent<PlayerMove>();
        if (_playerAutoMove == null) _playerAutoMove = GetComponent<PlayerAutoMove>();

        if (_playerMove != null) _playerMove.enabled = !auto;
        if (_playerAutoMove != null) _playerAutoMove.enabled = auto;

        AutoModeChanged?.Invoke(auto);
    }

    public void ToggleAuto()
    {
        SetAuto(!_isAutoMode);
    }

    public void GetBomb(int var)
    {
        _bomb += var;
    }

    public void AddBulletDamage(float value)
    {
        _bulletDamageUP = Mathf.Min(_bulletDamageUP + value, _maxBulletDamageUP);
    }

    private void CoolDownTimer()
    {
        if (_coolDown > 0) _coolDown -= Time.deltaTime;
    }

    private void Fire()
    {
        if (BulletPool.Instance == null)
        {
            return;
        }
        SpawnBullet(BulletType.Main, LeftFirePoint);
        SpawnBullet(BulletType.Main, RightFirePoint);
        SpawnBullet(BulletType.Sub, SubLeftFirePoint);
        SpawnBullet(BulletType.Sub, SubRightFirePoint);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPlayerShootSound();
        }
        _coolDown = _coolDownTime;
    }

    private void SpawnBullet(BulletType type, Transform firePoint)
    {
        if (firePoint == null)
        {
            return;
        }

        Bullet bullet = BulletPool.Instance.GetBullet(type);
        if (bullet != null)
        {
            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = firePoint.rotation;
            bullet.SetBonusDamage(_bulletDamageUP);
        }
    }

    private void UseBomb()
    {
        if (_bomb <= 0) return;

        if (_mainCamera == null)
        {
            _mainCamera = Camera.main;
        }
        if (_mainCamera == null)
        {
            return;
        }

        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            if (enemy == null) continue;
            Vector3 viewportPos = _mainCamera.WorldToViewportPoint(enemy.transform.position);
            if (viewportPos.x >= 0f && viewportPos.x <= 1f && viewportPos.y >= 0f && viewportPos.y <= 1f)
            {
                enemy.TakeDamage(_bombDamage);
            }
        }

        _bomb--;
    }

    private void PlayerAttacking()
    {
        if (_coolDown <= 0)
        {
            if (_isAutoMode)
            {
                Fire();
            }
            else if (_inputReader != null && _inputReader.IsAttackHeld)
            {
                Fire();
            }
        }
        if (_inputReader != null && _inputReader.WasBombPressedThisFrame && _bomb > 0)
        {
            UseBomb();
        }
    }

    private void Check1Num()
    {
        if (_inputReader != null && _inputReader.WasToggleAutoPressedThisFrame)
        {
            ToggleAuto();
        }
    }

    private void Update()
    {
        CoolDownTimer();
        PlayerAttacking();
        Check1Num();
    }

    public void CoolDownUpgrade(float var)
    {
        _coolDownTime -= var;
        if (_coolDownTime < MinCoolDown)
        {
            _coolDownTime = MinCoolDown;
        }
    }

    public void CoolDownDowngrade(float var)
    {
        _coolDownTime += var;
        if (_coolDownTime > MaxCoolDown)
        {
            _coolDownTime = MaxCoolDown;
        }
    }
}