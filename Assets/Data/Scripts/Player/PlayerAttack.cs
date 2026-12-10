using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Vector3 offset;
    [SerializeField] private GameObject weapon;
    [SerializeField] private ProjectileSetting projectilePrefab;

    private InputAction attack;
    private float lastAttack;
    
    

    void Awake()
    {
        attack = new InputAction("Attack1", InputActionType.Button);
        attack.AddBinding("<Mouse>/leftButton");
    }
    void OnEnable()
    {
        attack.Enable();
    }
    void OnDisable()
    {
        attack.Disable();
    }
    void Update()
    {
        if (attack.IsPressed() && !GameState.Instance.playerDead && lastAttack < 0)
        {
            if (GameState.Instance.currentWeapon == null) return;
            lastAttack = GameState.Instance.currentWeapon.cooldown;
            ProjectileSetting projectileSetting = Instantiate(projectilePrefab, weapon.transform.TransformPoint(offset), transform.rotation);
            projectileSetting.Setup(GameState.Instance.currentWeapon);
        }
        lastAttack -= Time.deltaTime;
    }
}
