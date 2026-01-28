using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private DamageFlasher _damageFlasher;
    private bool _wasDamaged;

    private bool _canFlash;

    private void Start()
    {
        if (TryGetComponent(out _damageFlasher))
        {
            _canFlash = true;
        }
        else { _canFlash = false; }
    }

    private void Update()
    {
        //just a simple test by pressing the L key
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            _wasDamaged = true;
        }

        if (_wasDamaged && _canFlash)
        {
            _damageFlasher.Flash();
        }
    }
}
