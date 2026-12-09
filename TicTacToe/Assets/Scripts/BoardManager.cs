using System;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public static BoardManager Instance = null;
    private List<Slot> slots = new List<Slot>();
    private List<string> boardData;
    #region EventListener
    private Dictionary<string, Action<object>> SubscribedEvents;

    private void Awake() {
        if (Instance != null && Instance != this) {
			Destroy(gameObject);
			return;
		}
		Instance = this;

        slots = new List<Slot>();
        SubscribedEvents = new Dictionary<string, Action<object>> {
            { "RegisterSlot", Event_RegisterSlots },
            { "ResetGame", Event_ResetGame },
            { "IsValidPlayerMove", Event_CheckPlayerMove },
            { "OpponentMove", Event_OpponentResponse }
        };
    }

    private void OnEnable() {
        foreach (var pair in SubscribedEvents) {
            EventManager.StartListening(pair.Key, pair.Value);
        }
    }

    private void OnDisable() {
        foreach (var pair in SubscribedEvents) {
            EventManager.StopListening(pair.Key, pair.Value);
        }
    }
    #endregion

    private void Start() {
        CleanBoard();
    }
    
    private void CleanBoard() {
        boardData = new();
        for (int i = 0; i < 9; i++) {
            boardData.Add("");
        }
    }

    private void Event_RegisterSlots(object obj) {
        if (obj is Slot slot && !slots.Contains(slot)) {
            slots.Add(slot);
            SetSlot(slot, SlotState.BLANK);
            OrganizeBoardData();
        }
    }

    private void OrganizeBoardData() {
        slots.Sort((a, b) => a.GetID().CompareTo(b.GetID()));
    }

    private void Event_ResetGame(object _) {
        foreach (Slot s in slots) {
            SetSlot(s, SlotState.BLANK);
        }
        CleanBoard();
    }

    private void Event_UpdateBoard(object obj) {
        if (obj is int i) {
            string newVal = slots[i].GetSlotValue();
            UpdateBoard(i, newVal);
        }
    }

    private void UpdateBoard(int index, string slotVal) {
        boardData[index] = slotVal;
    }

    private void SetSlot(Slot s, SlotState state) {
        s.SetState(state);
    }

    private void Event_OpponentResponse(object obj) {
        if (obj is int i) {
            SetSlot(slots[i], SlotState.X);
            UpdateBoard(i, "X");
             if (IsTie()){
                EventManager.TriggerEvent("GameWin", SlotState.BLANK);
            }
            bool isWin = CheckWinStatus("X");
            if (isWin) {
                EventManager.TriggerEvent("GameWin", SlotState.X);
            } 
        }
    }

    private void Event_CheckPlayerMove(object obj) {
        if (obj is int i) {
            if (i < 0 || i >= boardData.Count || boardData[i] != "") { return; }

            SetSlot(slots[i], SlotState.O);
            UpdateBoard(i, "O");

            if (IsTie()){
                EventManager.TriggerEvent("GameWin", SlotState.BLANK);
            }
            bool isWin = CheckWinStatus("O");
            if (isWin) {
                EventManager.TriggerEvent("GameWin", SlotState.O);
            } else {
                EventManager.TriggerEvent("ConfirmPlayerMove", null);
            }
        }
    }

    private bool IsTie() {
        for (int i = 0; i < boardData.Count; i++) {
            if (string.IsNullOrEmpty(boardData[i])) { return false; }
        }
        return true;
    }

    private bool CheckWinStatus(string slotVal) {
        for (int i = 0; i < 3; i++) {
            int rowStart = i * 3;
            string row = boardData[rowStart] + boardData[rowStart + 1] + boardData[rowStart + 2];
            if (CheckWinCombo(row, slotVal)) { return true; }

            string col = boardData[i] + boardData[i + 3] + boardData[i + 6];
            if (CheckWinCombo(col, slotVal)) { return true; }
        }

        string diagRight = boardData[0] + boardData[4] + boardData[8];
        if (CheckWinCombo(diagRight, slotVal)) { return true; }

        string diagLeft = boardData[2] + boardData[4] + boardData[6];
        if (CheckWinCombo(diagLeft, slotVal)) { return true; }

        return false;
    }

    private bool CheckWinCombo(string combo, string slotVal) {
        return combo == slotVal + slotVal + slotVal;
    }

    private string ReadBoard() {
        return String.Join(",", boardData);
    }

    public List<string> GetBoard() {
        return boardData;
    }
}