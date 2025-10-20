using UnityEngine;
using static UnityEngine.InputSystem.InputAction;

public class PlayerController : MonoBehaviour
{
    private Movement movement;

    private void Awake()
    {
        movement = GetComponent<Movement>();
    }

    public void SetDirection(CallbackContext ctx)
    {
        if (ctx.phase == UnityEngine.InputSystem.InputActionPhase.Performed || ctx.phase == UnityEngine.InputSystem.InputActionPhase.Canceled)
        {
            Vector2 direction = ctx.ReadValue<Vector2>();
            movement.SetDirection(direction);
        }
    }
}