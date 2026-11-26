using UnityEngine;
// 아이템 프리팹과 스폰 확률을 하드코딩하지 않게 해주는 스크립트
[CreateAssetMenu(fileName = "ItemSpawnTable", menuName = "Scriptable Objects/Item Spawn Table")]
public class ItemSpawnTableSO : ScriptableObject
{
    [SerializeField] private ItemSpawnData[] _spawnList;
    public ItemSpawnData[] SpawnList => _spawnList;
    // 가중치가 0 이하인 항목은 선택 대상에서 제외한다.
    // 선택 가능한 항목이 없으면 경고를 한 번 남기고 null(선택 실패)을 반환한다.
    public GameObject GetRandomItemPrefab()
    {
        if (_spawnList == null || _spawnList.Length == 0)
        {
            return null;
        }
        float totalWeight = 0f;
        foreach (var item in _spawnList)
        {
            if (item.SpawnWeight <= 0f) continue;
            totalWeight += item.SpawnWeight;
        }
        if (totalWeight <= 0f)
        {
            Debug.LogWarning("[ItemSpawnTableSO] 선택 가능한 아이템이 없습니다. SpawnWeight가 0보다 큰 항목이 하나 이상 필요합니다.", this);
            return null;
        }
        float randomValue = UnityEngine.Random.Range(0f, totalWeight);
        float currentSum = 0f;
        foreach (var item in _spawnList)
        {
            if (item.SpawnWeight <= 0f) continue;
            currentSum += item.SpawnWeight;
            if (randomValue <= currentSum)
            {
                return item.Prefab;
            }
        }
        return null;
    }
}