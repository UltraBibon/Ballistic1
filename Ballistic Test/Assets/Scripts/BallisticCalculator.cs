using UnityEngine.InputSystem;
using UnityEngine;
using System.Collections;

public class BallisticCalculator : MonoBehaviour
{
    [SerializeField] private float _mussleVelocity = 50f;
    [SerializeField] private float _angle = 45f;
    [SerializeField] private Transform _cannon;
    [SerializeField] private GameObject _core;
    [SerializeField] private LineRenderer _trajectory;
    [SerializeField] private int _pointsCount;

    private void Start()
    {
        _trajectory.gameObject.transform.position = Vector3.zero;
        _trajectory.gameObject.transform.rotation = Quaternion.identity;
    }
    private void Update()
    {
        DrawTrajectory(_angle);
        if (Keyboard.current.spaceKey.wasPressedThisFrame) FireProject();
    }


    private void FireProject()
    {
        GameObject newcore = Instantiate(_core, _cannon.position, Quaternion.identity);
        Rigidbody rb = newcore.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 velocity = _cannon.forward * _mussleVelocity;
            rb.velocity = velocity;
        }

    }

    private Vector3 CalculateVelocity(float angle)
    {
        var vx = _mussleVelocity * Mathf.Cos(angle * Mathf.Deg2Rad);
        var vy = _mussleVelocity * Mathf.Sign(angle * Mathf.Deg2Rad);
        return _cannon.forward * vx + _cannon.up * vy;
    }



    private void DrawTrajectory(float angle)
    {
        _trajectory.positionCount = _pointsCount;
        var startPoint = _cannon.position;
        var velocity = CalculateVelocity(angle);


        for (var i = 0; i < _pointsCount; i++)
        {
            var t = i * 0.1f;
            var point = startPoint + velocity * t;
            point.y -= 0.5f * 9.81f * t * t;


            Vector3 gravity = Vector3.down * (_core.GetComponent<Rigidbody>().mass * 9.81f);
            Vector3 acceleration = gravity / _core.GetComponent<Rigidbody>().mass;
            _trajectory.SetPosition(i, point);
        }
    }
}

