using System.Collections.Generic;
using UnityEngine;

public class WeaponSettings : MonoBehaviour
{
    [SerializeField] private List<WeaponData> weaponDatas = new List<WeaponData>();

    public void SetWeapon(WeaponData weaponData)
    {
        GameState.Instance.currentWeapon = weaponData;
    }
}
