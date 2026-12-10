using TMPro;
using UnityEngine;

public class ShowWeaponName : MonoBehaviour
{
    [SerializeField] private TMP_Text weaponNameArea;
    [SerializeField] private SwitchWeapon switchWeapon;

    void Start()
    {
        UpdateWeaponNameArea();
    }
    void OnEnable()
    {
        switchWeapon.ShowWeaponName += UpdateWeaponNameArea;
    }
    void OnDisable()
    {
        switchWeapon.ShowWeaponName -= UpdateWeaponNameArea;
    }


    public void UpdateWeaponNameArea()
    {
        if (GameState.Instance.currentWeapon == null)
        {
            weaponNameArea.text = "";    
            return;
        }
        weaponNameArea.text = GameState.Instance.currentWeapon.weaponName;
    }
}
