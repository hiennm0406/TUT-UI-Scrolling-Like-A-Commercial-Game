using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject _objectToSpawn;
    [SerializeField] private float _timeBetweenSpawns;

    private float _timer;

    private void Update()
    {
        _timer += Time.deltaTime;

        if (_timer >= _timeBetweenSpawns)
        {
            _timer = 0;
            GameObject newSpawnedObj = Instantiate(_objectToSpawn, transform.position, Quaternion.identity);
        }
    }
}
