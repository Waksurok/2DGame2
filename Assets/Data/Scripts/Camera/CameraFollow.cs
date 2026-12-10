using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float smoothSpeed;
    private GameObject player;
    private Vector3 velocity;
    private InputAction onOff;

    void Awake()
    {
        onOff = new InputAction("isCameraFollow", InputActionType.Button);
        onOff.AddBinding("<Keyboard>/tab");
        player = GameObject.FindWithTag("Player");
    }
    void OnEnable()
    {
        onOff.Enable();
    }
    void OnDisable()
    {
        onOff.Disable();
    }
    void Update()
    {
        if (onOff.WasPressedThisFrame())
        {
            GameState.Instance.cameraCanMove = !GameState.Instance.cameraCanMove;
            Debug.Log($"Camera can move: {GameState.Instance.cameraCanMove}");
        }
    }

    void LateUpdate()
    {
        if(player == null) return;
        if (GameState.Instance.cameraCanMove && !GameState.Instance.playerDead)
        {
            Vector3 pos = player.transform.position;
            pos.z = transform.position.z;
            transform.position = Vector3.SmoothDamp(transform.position, pos, ref velocity, smoothSpeed);
        }
    }
}
