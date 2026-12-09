using System;
using System.Collections.Generic;
using UnityEngine;

public class WinState : State
{
    private Dictionary<string, Action<object>> subscribedEvents;

    protected override void OnEnter()
    {
    }

    protected override void OnExit()
    {
    }
}