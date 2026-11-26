using UnityEngine;
// 배경 스크롤 스크립트 
public class BackgroundScroll : MonoBehaviour
{
    [SerializeField] private float _scrollSpeed = 0.1f;
    private Material _material;
    private float _offsetY = 0f;
    private void Awake()
    {
        var renderer = GetComponent<Renderer>();
        if (renderer == null)
        {
            // Renderer가 없으면 머티리얼을 얻을 수 없으므로 컴포넌트를 끈다.
            Debug.LogError("[BackgroundScroll] Renderer 컴포넌트를 찾을 수 없습니다. 배경 스크롤을 비활성화합니다.", this);
            enabled = false;
            return;
        }
        _material = renderer.material;
    }
    private void OnDestroy()
    {
        // renderer.material이 만든 런타임 머티리얼 인스턴스를 정리한다.
        if (_material != null) Destroy(_material);
    }
    private void Update()
    {
        _offsetY += _scrollSpeed * Time.deltaTime;
        _material.SetTextureOffset("_BaseMap", new Vector2(0, _offsetY));
    }
}