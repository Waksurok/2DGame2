using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwitchWeapon : MonoBehaviour
{
    public Action ShowWeaponName;
    private InputAction switchWeapon;

    void Awake()
    {
        switchWeapon = new InputAction("SwitchWeapon", InputActionType.Value);
        switchWeapon.AddBinding("<Keyboard>/1");
        switchWeapon.AddBinding("<Keyboard>/2");
        switchWeapon.AddBinding("<Keyboard>/3");
        switchWeapon.AddBinding("<Keyboard>/4");
    }
    void OnEnable()
    {
        switchWeapon.performed += OnSwitchWeapon;
        switchWeapon.Enable();
    }
    void OnDisable()
    {
        switchWeapon.performed -= OnSwitchWeapon;
        switchWeapon.Disable();
    }

    private void OnSwitchWeapon(InputAction.CallbackContext callbackContext)
    {
        switch (callbackContext.control.name)
        {
            case "1":
                    if (GameState.Instance.weaponDatas.Length > 0)
                        GameState.Instance.currentWeapon = GameState.Instance.weaponDatas[0];
                    break;
                case "2":
                    if (GameState.Instance.weaponDatas.Length > 1)
                        GameState.Instance.currentWeapon = GameState.Instance.weaponDatas[1];
                    break;
                case "3":
                    if (GameState.Instance.weaponDatas.Length > 2)
                        GameState.Instance.currentWeapon = GameState.Instance.weaponDatas[2];
                    break;
                case "4":
                    if (GameState.Instance.weaponDatas.Length > 3)
                        GameState.Instance.currentWeapon = GameState.Instance.weaponDatas[3];
                    break;
        }
        ShowWeaponName?.Invoke();
    }
}
