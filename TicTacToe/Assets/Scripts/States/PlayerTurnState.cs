using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTurnState : State
{
    private const SlotState AssignedState = SlotState.O;
    #region EventListener
    private Dictionary<string, Action<object>> subscribedEvents;

    public PlayerTurnState()
    {
        subscribedEvents = new Dictionary<string, Action<object>>
        {
            { "SlotClicked", Event_SlotClicked },
            { "ConfirmPlayerMove", Event_ConfirmPlayerMove }
        };
    }

    protected override void OnEnter()
    {
        foreach (var pair in subscribedEvents)
        {
            EventManager.StartListening(pair.Key, pair.Value);
        }
    }

    protected override void OnExit()
    {
        foreach (var pair in subscribedEvents)
        {
            EventManager.StopListening(pair.Key, pair.Value);
        }
    }
    #endregion

    private void Event_SlotClicked(object obj)
    {
        EventManager.TriggerEvent("IsValidPlayerMove", obj);
    }

    private void Event_ConfirmPlayerMove(object _)
    {
        if (sc != null)
        {
            sc.ChangeState(sc.opponentState);
        }
    }
}