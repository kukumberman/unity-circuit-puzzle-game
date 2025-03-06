using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class SimpleUnityTimeout : MonoBehaviour
{
    private readonly List<Coroutine> _list = new List<Coroutine>();

    public int SetTimeout(Action action, int milliseconds)
    {
        var wait = new WaitForSeconds(milliseconds / 1000f);

        var index = _list.Count;

        var coroutine = StartCoroutine(MyCoroutine(action, wait));

        _list.Add(coroutine);

        return index;
    }

    public void ClearTimeout(int id)
    {
        if (id >= 0 && id < _list.Count)
        {
            var coroutine = _list[id];
            StopCoroutine(coroutine);
        }
    }

    private IEnumerator MyCoroutine(Action action, YieldInstruction wait)
    {
        yield return wait;

        action();
    }
}
