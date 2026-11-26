using UnityEngine;

// 키보드 입력에 따라서 플레이어 이동을 처리하는 스크립트
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerMove : MonoBehaviour
{
    private const float AnimationDeadZone = 0.3f;

    private Animator _animator;
    private PlayerSpeedControl _playerSpeedControl;
    private PlayerInputReader _inputReader;
    [SerializeField] private TrailRenderer _trailRenderer;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _inputReader = GetComponent<PlayerInputReader>();
    }

    private void Start()
    {
        _playerSpeedControl = GetComponent<PlayerSpeedControl>();
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        var h = _inputReader != null ? _inputReader.Move.x : 0f;
        var v = _inputReader != null ? _inputReader.Move.y : 0f;

        if (_trailRenderer != null)
        {
            if (v < 0)
            {
                _trailRenderer.emitting = false;
            }
            else
            {
                _trailRenderer.emitting = true;
            }
        }

        int animX = 0;
        if (h > AnimationDeadZone)
        {
            animX = 1;
        }
        else if (h < -AnimationDeadZone)
        {
            animX = -1;
        }

        if (_animator != null)
        {
            _animator.SetInteger("x", animX);
        }

        var direction = new Vector2(h, v).normalized;
        if (_playerSpeedControl == null)
        {
            return;
        }
        transform.position += (Vector3)direction * _playerSpeedControl.PlayerSpeed * Time.deltaTime;
    }
}