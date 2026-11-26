using UnityEngine;
// 키보드 입력에 따라서 플레이어의 이동 속도를 결정하는 스크립트 
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerSpeedControl : MonoBehaviour
{
    public float PlayerSpeed { get; private set; } = 5f;
    private PlayerInputReader _inputReader;

    private void Awake()
    {
        _inputReader = GetComponent<PlayerInputReader>();
    }

    private void Update()
    {
        SpeedControl();
    }
    private void SpeedControl()
    {
        if (_inputReader != null && _inputReader.WasSpeedUpPressedThisFrame)
        {
            SpeedUp(1f);
        }
        if (_inputReader != null && _inputReader.WasSpeedDownPressedThisFrame)
        {
            SpeedDown(1f);
        }
    }
    public void SpeedUp(float value)
    {
        PlayerSpeed = Mathf.Max(PlayerSpeed + value, 0f);
    }
    public void SpeedDown(float value)
    {
        PlayerSpeed = Mathf.Max(PlayerSpeed - value, 0f);
    }
}