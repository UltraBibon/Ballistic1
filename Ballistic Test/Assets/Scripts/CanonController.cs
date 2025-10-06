
using UnityEngine.InputSystem;
using UnityEngine;

public class CanonController : MonoBehaviour
{
    [Header("Настройка движения")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _rotSpeed = 90f;

    [Header("Настройки стрельбы")]
    [SerializeField] private GameObject _core;
    [SerializeField] private Transform _muzzle;

    private Rigidbody _rb;
    private Vector2 _moveInput;
    private float _rotInput;
    private float _currentRot;

    private TrajectoryRenderer _traj;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _traj = GetComponent<TrajectoryRenderer>();
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _traj.UpdateParams();
            Fire();

        }
    }

    private void FixedUpdate()
    {
        Movement();
        Rotation();
    }

    private void Movement()
    {
        _moveInput = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) _moveInput.y += 1f;
        if (Keyboard.current.sKey.isPressed) _moveInput.y -= 1f;
        if (Keyboard.current.dKey.isPressed) _moveInput.x += 1f;
        if (Keyboard.current.aKey.isPressed) _moveInput.x -= 1f;
        _moveInput = Vector2.ClampMagnitude(_moveInput, 1f);
        
        Vector3 newDir = new Vector3(_moveInput.x, 0f, _moveInput.y) *_moveSpeed;

        _rb.MovePosition(_rb.position + newDir * Time.fixedDeltaTime);
    }

    private void Rotation() 
    {
        _rotInput = 0f;

        if (Keyboard.current.qKey.isPressed)
            _rotInput += 1f;

        if (Keyboard.current.eKey.isPressed)
            _rotInput -= 1f;

        _currentRot += _rotInput * _rotSpeed * Time.fixedDeltaTime;
        _currentRot = Mathf.Clamp(_currentRot, -80, 30);

        _muzzle.localRotation = Quaternion.Euler(_currentRot, 0f, 0f);
    }

    private void Fire()
    {
        GameObject newCore = Instantiate(_core, _muzzle.position, Quaternion.identity);
        var qd = newCore.GetComponent<QuadraticDrag>();
        var physParams = _traj.GetPhysicalParams();
        Vector3 launchVelocity = _traj.GetPhysicalVelocity();

        qd.SetPhysicalParams(
            physParams.mass,
            physParams.radius,
            physParams.dragCoefficient,
            physParams.airDensity,
            physParams.wind,
            launchVelocity
        );
    }
}
