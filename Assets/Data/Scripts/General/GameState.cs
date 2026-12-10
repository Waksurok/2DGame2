using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState Instance {get; private set;}
    public float playerHp = 100;
    public bool playerCanMove = true;
    public bool playerDead = false;
    public WeaponData currentWeapon;
    public WeaponData[] weaponDatas = new WeaponData[4];
    public bool cameraCanMove = true;

    void Awake()
    {
        Instance = this;
    }
}
