using System;
using System.Collections.Generic;
using UnityEngine;

public class StateController : MonoBehaviour
{
    private State currentState;

    public PlayerTurnState playerState = new();
    public OpponentTurnState opponentState = new();
    public WinState winState = new();

    #region EventListener
    private Dictionary<string, Action<object>> subscribedEvents;
    
    private void Awake() {
        subscribedEvents = new Dictionary<string, Action<object>> {
            { "ResetGame", Event_ResetGame },
            { "GameWin", Event_Win },
        };
    }

    private void OnEnable() {
        foreach (var pair in subscribedEvents) {
            EventManager.StartListening(pair.Key, pair.Value);
        }
    }

    private void OnDisable() {
        foreach (var pair in subscribedEvents) {
            EventManager.StopListening(pair.Key, pair.Value);
        }
    }
    #endregion

    private void Start() {
        ChangeState(playerState);
    }

    private void Update() {
        if (currentState != null) {
            currentState.OnStateUpdate();
        }
    }

    public void ChangeState(State newState) {
        if (newState == null) { return; }

        if (currentState != null) {
            currentState.OnStateExit();
        }

        currentState = newState;
        currentState.OnStateEnter(this);
    }

    private void Event_ResetGame(object _) {
        ChangeState(playerState);
    }

    private void Event_Win(object _) {
        ChangeState(winState);
    }
}