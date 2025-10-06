using UnityEngine;

[RequireComponent(typeof(LineRenderer))]

public class TrajectoryRenderer : MonoBehaviour
{
    [Header("Отрисовка")]
    [SerializeField] private int _pointsCount = 30;
    [SerializeField] private float _timeStep = 0.1f;
    [SerializeField] private float _widthLine = 0.02f;
    [SerializeField] private Transform _launchPoint;
    private LineRenderer _line;

    [Header("Физика воздуха")]
    [SerializeField] private float _mass = 1f;             // кг
    [SerializeField] private float _radius = 0.1f;         // м
    [SerializeField] private float _dragCoefficient = 0.47f;// сфера
    [SerializeField] private float _airDensity = 1.225f;   // кг/м^3
    [SerializeField] private Vector3 _wind = Vector3.zero; // м/с

    [SerializeField] private float _launchSpeed = 1f;

    [Header("Столкновения")]
    [SerializeField] private LayerMask _collisionMask = ~0; 
    [SerializeField] private float _surfaceBackOffset = 0.005f; 
    [SerializeField] private QueryTriggerInteraction _triggerInteraction = QueryTriggerInteraction.Ignore;


    [Header("Случайные параметры")]
    [SerializeField] private float _minMass = 0.5f;
    [SerializeField] private float _maxMass = 2f;
    [SerializeField] private float _minRadius = 0.05f;
    [SerializeField] private float _maxRadius = 0.2f;
    [SerializeField] private bool _useRandomParams = true;

    private float _area; // π r^2

    private void Awake()
    {
        _line = GetComponent<LineRenderer>();
        _line.useWorldSpace = true;
        _line.material = new Material(Shader.Find("Sprites/Default"));
    }

    private void Update()
    {
        Vector3 startVelocity = _launchPoint.forward * _launchSpeed;
        DrawWithAirEuler(_launchPoint.position, startVelocity);
        _line.startWidth = _widthLine;
    }


    public void DrawWithAirEuler(Vector3 startPosition, Vector3 startVelocity)
    {
        Vector3 p = startPosition;   // текущая позиция центра
        Vector3 v = startVelocity;   // текущая скорость
        _line.positionCount = 0;

        Vector3[] points = new Vector3[_pointsCount];

        for (int i = 0; i < _pointsCount; i++)
        {
            points[i] = p;

            // Считаем ускорение: g + Fd/m, Fd = -0.5*rho*Cd*A*|v_rel|*v_rel
            Vector3 vRel = v - _wind;
            float speed = vRel.magnitude;
            Vector3 drag = speed > 1e-6f
                ? (-0.5f * _airDensity * _dragCoefficient * _area * speed) * vRel: Vector3.zero;
            Vector3 a = Physics.gravity + drag / _mass;

            Vector3 vNext = v + a * _timeStep;
            Vector3 pNext = p + vNext * _timeStep;

            Vector3 segment = pNext - p;
            float dist = segment.magnitude;

            if (dist > 1e-6f)
            {
                RaycastHit hit;

                if (Physics.SphereCast(p, _radius, segment.normalized, out hit, dist, _collisionMask, _triggerInteraction))
                {
                    Vector3 hitPoint = hit.point - segment.normalized * _surfaceBackOffset;
                    _line.positionCount = i + 2;
                    _line.SetPositions(points);
                    _line.SetPosition(i + 1, hitPoint);
                    return;
                }
            }

            p = pNext;
            v = vNext;

            _line.positionCount = i + 1;
        }

        _line.SetPositions(points);
    }

    public (float mass, float radius, float dragCoefficient, float airDensity, Vector3 wind, float area) GetPhysicalParams()
    {
        return (_mass, _radius, _dragCoefficient, _airDensity, _wind, _area);
    }

    public Vector3 GetPhysicalVelocity() 
    {
        return _launchPoint.forward * _launchSpeed;        
    }

    public void UpdateParams()
    {
        _mass = Random.Range(_minMass, _maxMass);
        _radius = Random.Range(_minRadius, _maxRadius);
        _area = Mathf.PI * _radius * _radius;
    }
}