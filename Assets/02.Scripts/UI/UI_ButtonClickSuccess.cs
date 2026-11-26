using UnityEngine;
using UnityEngine.UI;
// 버튼 클릭 효과 재사용하는 스크립트 
public class UI_ButtonClickSuccess : MonoBehaviour
{
    [SerializeField] private AnimationCurve _bumpCurve;

    private bool _isBumping;
    private float _elapsedTime;
    private const float BumpDuration = 0.1f;
    private const float BumpScale = 1.1f;

    public void PlaySuccessAnimation()
    {
        _isBumping = true;
        _elapsedTime = 0;
    }
    private void OnDisable()
    {
        // 연출 도중 비활성화되어도 크기가 커진 채 남지 않게 한다.
        _isBumping = false;
        transform.localScale = Vector3.one;
    }
    private void Update()
    {
        if (!_isBumping) return;
        _elapsedTime += Time.deltaTime;
        if (_elapsedTime > BumpDuration)
        {
            transform.localScale = Vector3.one;
            _isBumping = false;
            return;
        }
        float time = _elapsedTime / BumpDuration;
        float curveValue = (_bumpCurve != null && _bumpCurve.length > 0)
            ? _bumpCurve.Evaluate(time)
            : Mathf.Sin(time * Mathf.PI);
        transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * BumpScale, curveValue);
    }
}