using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class EnemyBase : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float _maxHealth;

    private CircleCollider2D _circleColl;

    private void Reset()
    {
        _circleColl = GetComponent<CircleCollider2D>();
        _circleColl.isTrigger = true;
        _circleColl.radius = 3f;
    }
}
