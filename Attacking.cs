using UnityEngine;
using UnityEngine.InputSystem;

public class Attacking : MonoBehaviour
{
    [SerializeField] private InputActionReference attack;
    [SerializeField] private Collider2D collider;




    private void Attack(InputAction.CallbackContext context)
    {
        Debug.Log("is attacking");
        collider.enabled = context.ReadValue<float>() > 0;
    }
    private void OnEnable()
    {
        attack.action.performed += Attack;
        attack.action.canceled += Attack;
    }

    private void OnDisable()
    {
        attack.action.performed -= Attack;
        attack.action.canceled -= Attack;
    }
}
