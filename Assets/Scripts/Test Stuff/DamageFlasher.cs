using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageFlasher : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    private Material _mat;
    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _mat = _spriteRenderer.material;
    }

    public void Flash()
    {
        StartCoroutine(DamageFlash());
    }

    #region Coroutine stuff
    private IEnumerator DamageFlash()
    {
        //blah blah
        //more stuff
        //this is annoying
        //why am i like this?
        yield return null;
    }
    #endregion
}
