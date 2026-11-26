using UnityEngine;

// 플레이어 이동을 제한하는 스크립트 
public class PlayerBoundary : MonoBehaviour
{
    [SerializeField] private float _wrapBoundaryX;
    [SerializeField] private float _maxPositionY;
    [SerializeField] private float _minPositionY;

    // 자동 이동이 화면 끝 순환(wrap) 경계를 넘지 않도록 읽을 수 있게 노출한다.
    public float WrapBoundaryX => _wrapBoundaryX;

    private void Update()
    {
        var pos = transform.position;
        if (pos.y < _minPositionY) pos.y = _minPositionY;
        if (pos.y > _maxPositionY) pos.y = _maxPositionY;
        if (pos.x < _wrapBoundaryX * -1)
        {
            pos.x = _wrapBoundaryX;
        }
        if (pos.x > _wrapBoundaryX)
        {
            pos.x = _wrapBoundaryX * -1;
        }
        transform.position = pos;
    }
}