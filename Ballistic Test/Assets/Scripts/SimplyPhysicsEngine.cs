using UnityEngine;
using Unity;

public class SimplyPhysicsEngine : MonoBehaviour
{
    [SerializeField] private float _mass = 1f;
    [SerializeField] private bool _useGravity = true;
    [SerializeField] private Vector3 _windForce;

    private const float gravityConst = 9.8f;

    private Vector3 _netforce;
    private ForceVisualizers _forceVisualizers;
    private Vector3 _velocity = Vector3.zero;


    private void Start()
    {
        _forceVisualizers = GetComponent<ForceVisualizers>();
    }
    private void FixedUpdate()
    {
        _netforce = Vector3.zero;
        _forceVisualizers.ForceClear();
        if (_useGravity)
        {
            Vector3 gravity = Vector3.down * (_mass * gravityConst);
            ApplyForce(gravity, Color.cyan, "Gravity");
        }


        ApplyForce(_windForce, Color.yellow, "WindForce");
        _forceVisualizers.AddForce(_netforce, Color.blue, "NetForce");

        Vector3 acceleration = _netforce / _mass;
        _velocity += acceleration * Time.fixedDeltaTime;
        transform.position += _velocity * Time.fixedTime;
    }



    private void ApplyForce(Vector3 force, Color color, string name)
    {
        _netforce += force;
        _forceVisualizers.AddForce(force, color, name);
    }
}
