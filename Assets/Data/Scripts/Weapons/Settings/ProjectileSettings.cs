using UnityEngine;
public enum ProjectileDirection {None, Ahead, Waves}
public class ProjectileSetting : MonoBehaviour
{
    [SerializeField] private GameObject visual;
    [SerializeField] private GameObject hitbox;
    private Rigidbody2D rb;
    private ProjectileState state;
    private WeaponData weaponData1;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        state.time += Time.fixedDeltaTime;
        state.position = rb.position;
        state.velocity = rb.linearVelocity;

        rb.linearVelocity = weaponData1.trajectory.GetVelocity(state);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject, 0.1f);
        }
        if (weaponData1.onHitDestroy && !collision.gameObject.CompareTag("Enemy"))
            Destroy(gameObject);
    }

    public void Setup(WeaponData weaponData)
    {
        weaponData1 = weaponData;
        gameObject.name = weaponData.projectileName;
        SpriteRenderer spriteRenderer = visual.GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = weaponData.projectileSprite;
        CircleCollider2D hitboxCollider = hitbox.GetComponent<CircleCollider2D>();
        hitboxCollider.radius = spriteRenderer.sprite.bounds.size.x/2;
        state = new ProjectileState
        {
            forward = transform.up,
            side = transform.right,
            speed = weaponData.projectileSpeed
        };
        Destroy(gameObject, weaponData.lifeTime);
    }
}
