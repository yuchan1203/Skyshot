using UnityEngine;

public class GetRandomEnemy : MonoBehaviour
{
    [SerializeField] private EnemySpawnTableSO _spawnTable;
    // 가중치가 0 이하인 항목은 선택 대상에서 제외한다.
    // 선택 가능한 항목이 없으면 경고를 한 번 남기고 null(선택 실패)을 반환한다.
    public GameObject GetRandomEnemyPrefab()
    {
        if (_spawnTable == null || _spawnTable.SpawnList == null || _spawnTable.SpawnList.Length == 0)
        {
            return null;
        }
        var spawnList = _spawnTable.SpawnList;
        float totalWeight = 0f;
        foreach (var enemy in spawnList)
        {
            if (enemy.SpawnWeight <= 0f) continue;
            totalWeight += enemy.SpawnWeight;
        }
        if (totalWeight <= 0f)
        {
            Debug.LogWarning("[GetRandomEnemy] 선택 가능한 적이 없습니다. SpawnWeight가 0보다 큰 항목이 하나 이상 필요합니다.", this);
            return null;
        }
        float randomValue = UnityEngine.Random.Range(0f, totalWeight);
        float currentSum = 0f;
        foreach (var enemy in spawnList)
        {
            if (enemy.SpawnWeight <= 0f) continue;
            currentSum += enemy.SpawnWeight;
            if (randomValue <= currentSum)
            {
                return enemy.Prefab;
            }
        }
        return null;
    }
}