using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public Vector2 AttackDirection { get; private set; }
    [SerializeField] private float gamepadDeadzone = 0.15f;
    private Vector2 _rawMousePosition;
    private bool _isUsingGamepad = false;
    public bool AttackTriggered { get; private set; }

    private void Update()
    {
        if (!_isUsingGamepad && Camera.main != null)
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(_rawMousePosition);
            mouseWorldPos.z = 0;

            Vector2 dirToMouse = ((Vector2)mouseWorldPos - (Vector2)transform.position);

            if (dirToMouse.sqrMagnitude > 0.01f)
            {
                AttackDirection = dirToMouse.normalized;
            }
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    public void OnAttackDirection(InputAction.CallbackContext context)
    {
        if (context.control.device is Gamepad)
        {
            Vector2 gamepadInput = context.ReadValue<Vector2>();
            if (gamepadInput.sqrMagnitude > gamepadDeadzone * gamepadDeadzone)
            {
                _isUsingGamepad = true;
                AttackDirection = gamepadInput.normalized;
            }
        }
        else
        {
            if (context.performed)
            {
                _isUsingGamepad = false;
                _rawMousePosition = context.ReadValue<Vector2>();
            }
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        
        if (context.started)
        {
            AttackTriggered = true;
        }
    }

    public void ConsumeAttack()
    {
        AttackTriggered = false;
    }
}