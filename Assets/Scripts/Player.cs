using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private float _groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask _groundLayer;

    [Header("Shooting")]
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _bulletForce = 15f;

    [Header("HP")]
    [SerializeField] private int _maxHP = 3;
    [SerializeField] private TMP_Text _hpText;

    private Rigidbody2D _rb;
    private int _hp;
    private bool _isGrounded;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _hp = _maxHP;
    }

    private void Start()
    {
        UpdateHPText();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        float horizontal = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) horizontal -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) horizontal += 1f;

        _rb.linearVelocity = new Vector2(horizontal * _moveSpeed, _rb.linearVelocity.y);

        _isGrounded = Physics2D.OverlapCircle(_groundCheck.position, _groundCheckRadius, _groundLayer);

        if (keyboard.spaceKey.wasPressedThisFrame && _isGrounded)
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpForce);

        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            Shoot();
    }

    private void Shoot()
    {
        if (_bulletPrefab == null || _firePoint == null) return;
        var bullet = Instantiate(_bulletPrefab, _firePoint.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().AddForce(Vector2.right * _bulletForce, ForceMode2D.Impulse);
    }

    public void TakeDamage(int damage)
    {
        _hp -= damage;
        UpdateHPText();
        if (_hp <= 0)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void UpdateHPText()
    {
        if (_hpText != null)
            _hpText.text = $"HP: {_hp}";
    }
}
