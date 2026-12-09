using UnityEngine;
public enum ProjectileDirection {None, Ahead}
public class ProjectileSetting : MonoBehaviour
{
    [SerializeField] private GameObject visual;
    [SerializeField] private GameObject hitbox;
    private Rigidbody2D rb;
    private WeaponData weaponData1;
    private float lifeTime;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        if(weaponData1.direction == ProjectileDirection.Ahead)
        {
            rb.linearVelocity = transform.up * weaponData1.projectileSpeed;
        }
    }
    void Update()
    {
        if (lifeTime < 0)
        {
            Destroy(gameObject);
        }
        lifeTime -= Time.deltaTime;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            Destroy(collision.gameObject);
        }
        if (weaponData1.isDestroyWhenTouchItself)
            Destroy(gameObject);
    }

    public void Setup(WeaponData weaponData)
    {
        weaponData1 = weaponData;
        SpriteRenderer spriteRenderer = visual.GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = weaponData.projectileSprite;
        CircleCollider2D hitboxCollider = hitbox.GetComponent<CircleCollider2D>();
        hitboxCollider.radius = spriteRenderer.sprite.bounds.size.x/2;
        lifeTime = weaponData.lifeTime;
    }
}
