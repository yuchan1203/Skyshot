using UnityEngine;

public class PlayerAutoMove : MonoBehaviour
{
    private const float AlignThreshold = 0.2f;
    private const float DangerDistance = 2.5f;

    [SerializeField] private float _speed;
    [SerializeField] private float _retargetInterval = 0.25f;

    private GameObject _target = null;
    private float _retargetTimer = 0f;
    private PlayerSpeedControl _playerSpeedControl;

    private void Start()
    {
        _playerSpeedControl = GetComponent<PlayerSpeedControl>();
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
        if (_target == null || !_target.activeInHierarchy) return;

        Vector2 diff = _target.transform.position - transform.position;
        float distance = Vector2.Distance(transform.position, _target.transform.position);
        float dirX = 0f;

        if (distance < DangerDistance)
        {
            if (Mathf.Abs(diff.x) < 0.0001f)
            {
                dirX = 1f;
            }
            else
            {
                dirX = -Mathf.Sign(diff.x);
            }
        }
        else if (Mathf.Abs(diff.x) > AlignThreshold)
        {
            dirX = Mathf.Sign(diff.x);
        }
        else
        {
            dirX = 0f;
        }

        float speed = _playerSpeedControl != null ? _playerSpeedControl.PlayerSpeed : _speed;
        transform.position += new Vector3(dirX, 0f, 0f) * (speed * Time.deltaTime);
    }
}