using UnityEngine;
// 아이템 스폰을 담당하는 스크립트.
// 적 사망 시 아이템을 떨어뜨릴지는 EnemyDropHandler가 적별 확률(_chanceOfItem, 코드 기본값 10%)로 판정하고,
// 이 스크립트는 스폰 테이블에서 선택한 아이템을 실제로 생성한다.
public class ItemSpawner : MonoBehaviour
{
    public static ItemSpawner Instance { get; private set; }
    [SerializeField] private ItemSpawnTableSO _spawnTable;
    //private float _randomX;
    //private int _randomItem;
    private Vector2 _vector2;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void SpawnItem(Vector2 position)
    {
        if (_spawnTable == null) return;
        GameObject selectedPrefab = _spawnTable.GetRandomItemPrefab();
        if (selectedPrefab == null) return;
        Instantiate(selectedPrefab, position, Quaternion.identity);
    }
}