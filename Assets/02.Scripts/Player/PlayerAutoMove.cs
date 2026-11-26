using UnityEngine;

// 자동 모드에서 가장 가까운 적과 X 위치를 맞춰 위로 사격하고, 적이 가까워지면 옆으로 피하는 스크립트
public class PlayerAutoMove : MonoBehaviour
{
    private const float AlignThreshold = 0.2f;
    // 필드 전체 폭(PlayerBoundary의 순환 경계 기준)이 좁으므로 회피 거리도 그에 맞춰 작게 둔다.
    private const float DangerDistance = 1.5f;
    // 회피를 끝내는 거리. 경계 근처에서 접근/회피가 매 프레임 번갈아 일어나는 떨림을 막는다.
    private const float EvadeExitMargin = 0.5f;
    // 자동 이동은 화면 끝 순환(wrap)을 쓰지 않도록 경계에서 이만큼 안쪽까지만 이동한다.
    private const float EdgeMargin = 0.1f;

    [SerializeField] private float _speed;
    [SerializeField] private float _retargetInterval = 0.25f;

    private GameObject _target = null;
    private float _retargetTimer = 0f;
    private bool _isEvading = false;
    private PlayerSpeedControl _playerSpeedControl;
    private PlayerBoundary _playerBoundary;
    private Animator _animator;

    private void Start()
    {
        _playerSpeedControl = GetComponent<PlayerSpeedControl>();
        _playerBoundary = GetComponent<PlayerBoundary>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        UpdateTarget();
        Move();
    }

    private void UpdateTarget()
    {
        if (_target != null && _target.activeInHierarchy)
        {
            return;
        }

        _target = null;
        _isEvading = false;
        _retargetTimer -= Time.deltaTime;
        if (_retargetTimer <= 0f)
        {
            _retargetTimer = _retargetInterval;
            FindTarget();
        }
    }

    private void FindTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies == null || enemies.Length == 0) return;

        float minDistance = float.MaxValue;
        foreach (GameObject enemy in enemies)
        {
            if (enemy == null || !enemy.activeInHierarchy) continue;
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                _target = enemy;
            }
        }
    }

    private void Move()
    {
        if (_target == null || !_target.activeInHierarchy)
        {
            SetAnimationDirection(0f);
            return;
        }

        Vector2 diff = _target.transform.position - transform.position;
        float distance = diff.magnitude;
        UpdateEvadeState(distance);

        float dirX = 0f;
        if (_isEvading)
        {
            // 적의 반대쪽으로 피한다. 적과 X가 거의 같으면 임의로 오른쪽.
            dirX = Mathf.Abs(diff.x) < 0.0001f ? 1f : -Mathf.Sign(diff.x);
        }
        else if (Mathf.Abs(diff.x) > AlignThreshold)
        {
            dirX = Mathf.Sign(diff.x);
        }

        float speed = _playerSpeedControl != null ? _playerSpeedControl.PlayerSpeed : _speed;
        float limit = GetMoveLimitX();
        float currentX = transform.position.x;
        float nextX = Mathf.Clamp(currentX + dirX * speed * Time.deltaTime, -limit, limit);

        // 경계에 막혀 실제로 움직이지 못하면 방향도 0으로 본다(애니메이션이 제자리에서 재생되지 않게).
        float movedX = nextX - currentX;
        transform.position = new Vector3(nextX, transform.position.y, transform.position.z);
        SetAnimationDirection(Mathf.Abs(movedX) < 0.0001f ? 0f : Mathf.Sign(movedX));
    }

    private void UpdateEvadeState(float distance)
    {
        if (!_isEvading && distance < DangerDistance)
        {
            _isEvading = true;
        }
        else if (_isEvading && distance > DangerDistance + EvadeExitMargin)
        {
            _isEvading = false;
        }
    }

    private float GetMoveLimitX()
    {
        if (_playerBoundary == null) return float.MaxValue;
        return Mathf.Max(0f, _playerBoundary.WrapBoundaryX - EdgeMargin);
    }

    // PlayerMove가 꺼져 있는 동안에도 좌우 기동 애니메이션이 재생되도록 이동 방향을 알려 준다.
    private void SetAnimationDirection(float dirX)
    {
        if (_animator == null) return;
        _animator.SetInteger("x", dirX > 0f ? 1 : (dirX < 0f ? -1 : 0));
    }
}
