using UnityEngine;

public class QuadraticDrag : MonoBehaviour
{
    [SerializeField] private TrajectoryRenderer _traj;

    private float _mass;
    private float _radius;
    private float _dragCoefficient;
    private float _airDensity;
    private Vector3 _wind;
    private float _area;


    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.useGravity = true;
        _rb.drag = 0f;
        _rb.mass = _mass;
    }

    private void FixedUpdate()
    {
        Vector3 vRel = _rb.velocity - _wind;
        float speed = vRel.magnitude;
        if (speed < 1e-6f) return;

        Vector3 drag = -0.5f * _airDensity * _dragCoefficient * _area * speed * vRel;
        

        _rb.AddForce(drag, ForceMode.Force);
    }

    public void SetPhysicalParams(float m, float r, float Cd, float rho, Vector3 w, Vector3 initialVelocity)
    {
        _mass = Mathf.Max(0.001f, m);
        _radius = Mathf.Max(0.001f, r);
        _dragCoefficient = Mathf.Max(0f, Cd);
        _airDensity = Mathf.Max(0f, rho);
        _wind = w;
        _area = Mathf.PI * _radius * _radius;
        _rb.velocity = initialVelocity;
        _rb.mass = _mass;
        Debug.Log($"Скорость:{initialVelocity}");
    }

}
