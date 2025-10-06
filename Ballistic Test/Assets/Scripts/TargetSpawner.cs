using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class TargetSpawner : MonoBehaviour
{
    [Header("Настройки мишеней")]
    [SerializeField] private GameObject _targetPrefab;
    [SerializeField] private int _maxTargets = 5;
    [SerializeField] private float _spawnInterval = 5;
    [SerializeField] private float _spawnRadius = 10f;
    [SerializeField] private float _minHeight = 3f;
    [SerializeField] private float _maxHeight = 8f;

    [Header("Физические параметры мишеней")]
    [SerializeField] private float _minMass = 0.5f;
    [SerializeField] private float _maxMass = 2f;
    [SerializeField] private float _minRadius = 0.2f;
    [SerializeField] private float _maxRadius = 0.5f;
    [SerializeField] private float _minSpeed = 3f;
    [SerializeField] private float _maxSpeed = 8f;

    private int _currentTargetsCount = 0;   
    private Coroutine _spawnCoroutine;

    private void Start()
    {
        _spawnCoroutine = StartCoroutine(SpawnTargetCoroutine());
    }

    private IEnumerator SpawnTargetCoroutine()
    {
        while (true)
        {
            if (_currentTargetsCount < _maxTargets)
            {
                SpawnTarget();
            }

            yield return new WaitForSeconds(_spawnInterval);
        }
    }
    
    private void SpawnTarget()
    {
        Vector3 spawnPosition = GetRandomSpawnPosition();
        GameObject newTarget = Instantiate(_targetPrefab, spawnPosition, Quaternion.identity);

        Rigidbody rb = newTarget.GetComponent<Rigidbody>();
        float mass = Random.Range(_minMass, _maxMass);
        float radius = Random.Range(_minRadius, _maxRadius);
        float speed = Random.Range(_minSpeed, _maxSpeed);
        rb.mass = mass;
        rb.useGravity = false; 
        rb.drag = 0f;
        newTarget.transform.localScale = Vector3.one * (radius * 2f);
        Vector3 direction = new Vector3(Random.insideUnitCircle.normalized.x, 0f, Random.insideUnitCircle.normalized.y);
        rb.velocity = direction * speed;

        _currentTargetsCount++;
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Vector2 randomCircle = Random.insideUnitCircle.normalized * _spawnRadius;
        float randomHeight = Random.Range(_minHeight, _maxHeight);

        return new Vector3(randomCircle.x, randomHeight, randomCircle.y);
    }
}
