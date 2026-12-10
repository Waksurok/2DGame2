using UnityEngine;
using UnityEngine.InputSystem;

public class CursorLooking : MonoBehaviour
{
    void Update()
    {
        if (!GameState.Instance.playerDead)
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            Vector2 direction = mouseWorldPos - transform.position;

            transform.up = direction;
        }
    }
}
