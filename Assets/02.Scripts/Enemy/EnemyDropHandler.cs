using UnityEngine;

public class EnemyDropHandler : MonoBehaviour
{
    // 적별 아이템 드롭 확률(%). 코드 기본값은 10이며, 30% 고정이 아니다.
    [SerializeField] private float _chanceOfItem = 10f;

    private HealthComponent _health;

    private void Awake()
    {
        _health = GetComponent<HealthComponent>();
    }

    private void OnEnable()
    {
        if (_health == null) return;
        _health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        if (_health == null) return;
        _health.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        ScoreManager scoreManager = FindAnyObjectByType<ScoreManager>();
        if (scoreManager != null) scoreManager.AddKillScore();
        if (ItemSpawner.Instance != null && Random.value <= (_chanceOfItem / 100f))
        {
            ItemSpawner.Instance.SpawnItem(transform.position);
        }
        Destroy(gameObject);
    }
}