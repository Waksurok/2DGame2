using UnityEngine;

[CreateAssetMenu(menuName = "Weapons/Common weapon")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public float cooldown;
    public float damage;
    public Sprite projectileSprite;
    public float projectileSpeed;
    public ProjectileDirection direction;
    public float lifeTime;
    public bool isDestroyWhenTouchItself;
}
