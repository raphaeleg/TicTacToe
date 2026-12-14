using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TurnText : MonoBehaviour
{
    private TMP_Text txt;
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
        txt = GetComponent<TMP_Text>();
    }

    private void SetText(string s) {
        txt.text = s;
    }

    private void Event_ResetGame(object _) {
        SetText("YOUR TURN");
    }

    private void Event_Win(object obj) {
        if (obj is SlotState state) {
            switch (state){
                case SlotState.O:
                    SetText("YOU WON!");
                    break;
                case SlotState.X:
                    SetText("OPPONENT WON!");
                    break;
                default:
                    SetText("IT'S A DRAW!");
                    break;
            }
        }
    }
}
