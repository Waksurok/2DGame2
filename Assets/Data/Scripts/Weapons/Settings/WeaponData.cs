using UnityEngine;

[CreateAssetMenu(menuName = "Weapons/Common weapon")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public string projectileName;
    public float cooldown;
    public float damage;
    public Sprite projectileSprite;
    public float projectileSpeed;
    public TrajectoryData trajectory;
    public float lifeTime;
    public bool onHitDestroy;
}
