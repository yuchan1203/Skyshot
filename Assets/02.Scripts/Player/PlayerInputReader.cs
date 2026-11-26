using UnityEngine;
using UnityEngine.InputSystem;

// SkyshotControls 에셋의 Player 액션 맵을 읽어서 다른 플레이어 스크립트에 입력을 제공하는 스크립트
public class PlayerInputReader : MonoBehaviour
{
    private const string PlayerMapName = "Player";

    [SerializeField] private InputActionAsset _actions;

    private InputActionMap _playerMap;
    private InputAction _moveAction;
    private InputAction _attackAction;
    private InputAction _bombAction;
    private InputAction _toggleAutoAction;
    private InputAction _speedUpAction;
    private InputAction _speedDownAction;

    public Vector2 Move => _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
    public bool IsAttackHeld => _attackAction != null && _attackAction.IsPressed();
    public bool WasBombPressedThisFrame => _bombAction != null && _bombAction.WasPressedThisFrame();
    public bool WasToggleAutoPressedThisFrame => _toggleAutoAction != null && _toggleAutoAction.WasPressedThisFrame();
    public bool WasSpeedUpPressedThisFrame => _speedUpAction != null && _speedUpAction.WasPressedThisFrame();
    public bool WasSpeedDownPressedThisFrame => _speedDownAction != null && _speedDownAction.WasPressedThisFrame();

    private void OnEnable()
    {
        if (_actions == null)
        {
            Debug.LogError("[PlayerInputReader] InputActionAsset이 할당되지 않았습니다.", this);
            return;
        }

        _playerMap = _actions.FindActionMap(PlayerMapName);
        if (_playerMap == null)
        {
            Debug.LogError($"[PlayerInputReader] '{PlayerMapName}' 액션 맵을 찾을 수 없습니다.", this);
            return;
        }

        _moveAction = FindAction("Move");
        _attackAction = FindAction("Attack");
        _bombAction = FindAction("Bomb");
        _toggleAutoAction = FindAction("ToggleAuto");
        _speedUpAction = FindAction("SpeedUp");
        _speedDownAction = FindAction("SpeedDown");

        _playerMap.Enable();
    }

    private void OnDisable()
    {
        _playerMap?.Disable();
    }

    private InputAction FindAction(string actionName)
    {
        InputAction action = _playerMap.FindAction(actionName);
        if (action == null)
        {
            Debug.LogError($"[PlayerInputReader] '{actionName}' 액션을 찾을 수 없습니다.", this);
        }

        return action;
    }
}
