using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddForceToChain : MonoBehaviour
{
    [SerializeField] private float _pushForce = 5f;
    private Rigidbody2D _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    [ContextMenu("Use the Force")]
    public void UseTheForce()
    {
        _rb.AddForce(Vector2.right * _pushForce, ForceMode2D.Impulse);
    }
}
