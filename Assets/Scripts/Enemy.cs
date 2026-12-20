using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int _damage = 1;

    private bool _isDead;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        if (_rb != null)
        {
            _rb.bodyType = RigidbodyType2D.Dynamic;
            _rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_isDead) return;

        if (collision.gameObject.CompareTag("Bullet"))
        {
            _isDead = true;
            Destroy(collision.gameObject);
            if (_rb != null)
            {
                _rb.constraints = RigidbodyConstraints2D.None;
                _rb.bodyType = RigidbodyType2D.Dynamic;
            }
            return;
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            var player = collision.gameObject.GetComponent<Player>();
            if (player != null) player.TakeDamage(_damage);
        }
    }
}
