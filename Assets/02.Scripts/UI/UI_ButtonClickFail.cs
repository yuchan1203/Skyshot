using UnityEngine;
using System.Collections;
// 버튼 클릭 실패 시 좌우로 흔들리는 효과를 부여하는 스크립트
public class UI_ButtonClickFail : MonoBehaviour
{
    [SerializeField] private AnimationCurve _shakeCurve;
    private Coroutine _shakeCoroutine;
    private Vector3 _initialPosition;

    private const float ShakeDuration = 0.2f;
    private const float ShakeMagnitude = 10f;

    private void Awake()
    {
        _initialPosition = transform.localPosition;
    }

    private void OnDisable()
    {
        // 흔들리는 도중 비활성화되면 코루틴이 중단되므로 위치를 기준 위치로 되돌리고 상태를 정리한다.
        if (_shakeCoroutine != null)
        {
            StopCoroutine(_shakeCoroutine);
            _shakeCoroutine = null;
            transform.localPosition = _initialPosition;
        }
    }

    // 외부 스크립트에서 클릭 실패 시 1회 호출
    public void PlayFailAnimation()
    {
        if (_shakeCoroutine != null)
        {
            StopCoroutine(_shakeCoroutine);
            _shakeCoroutine = null;
            transform.localPosition = _initialPosition;
        }
        else
        {
            // 레이아웃 그룹이 위치를 확정한 뒤의 정지 상태 위치를 기준으로 삼는다.
            _initialPosition = transform.localPosition;
        }
        _shakeCoroutine = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        float elapsedTime = 0f;
        while (elapsedTime < ShakeDuration)
        {
            elapsedTime += Time.deltaTime;
            float time = Mathf.Clamp01(elapsedTime / ShakeDuration);
            float curveValue = (_shakeCurve != null && _shakeCurve.length > 0)
                ? _shakeCurve.Evaluate(time)
                : Mathf.Sin(time * Mathf.PI * 8f);

            transform.localPosition = _initialPosition + new Vector3(curveValue * ShakeMagnitude, 0, 0);
            yield return null;
        }

        transform.localPosition = _initialPosition;
        _shakeCoroutine = null;
    }
}