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

    private void UpdateBoard(int index, string slotVal) {
        boardData[index] = slotVal;
        EventManager.TriggerEvent("UpdatedBoard", boardData);
    }

    private void SetSlot(Slot s, SlotState state) {
        s.SetState(state);
    }

    private void Event_OpponentResponse(object obj) {
        if (obj is int i) {
            SetSlot(slots[i], SlotState.X);
            UpdateBoard(i, "X");

            if (CheckWin("X")) {
                EventManager.TriggerEvent("GameWin", SlotState.X);
            } else if (IsTie()) {
                EventManager.TriggerEvent("GameWin", SlotState.BLANK);
            }
        }
    }


    private void Event_CheckPlayerMove(object obj) {
        if (obj is int i) {
            if (boardData[i] != "") { return; }

            SetSlot(slots[i], SlotState.O);
            UpdateBoard(i, "O");

            if (CheckWin("O")) {
                EventManager.TriggerEvent("GameWin", SlotState.O);
            } else if (IsTie()) {
                EventManager.TriggerEvent("GameWin", SlotState.BLANK);
            } else {
                EventManager.TriggerEvent("ConfirmPlayerMove", null);
            }
        }
    }

    public bool IsTie(List<string> board = null) {
        List<string> targetBoard = board ?? boardData;
        for (int i = 0; i < targetBoard.Count; i++) {
            if (string.IsNullOrEmpty(targetBoard[i])) { return false; }
        }
        return true;
    }

    public bool CheckWin(string slotVal, List<string> board = null) {
        List<string> targetBoard = board ?? boardData;
        for (int i = 0; i < 3; i++) {
            int rowStart = i * 3;
            string row = targetBoard[rowStart] + targetBoard[rowStart + 1] + targetBoard[rowStart + 2];
            if (CheckWinCombo(row, slotVal)) { return true; }

            string col = targetBoard[i] + targetBoard[i + 3] + targetBoard[i + 6];
            if (CheckWinCombo(col, slotVal)) { return true; }
        }

        string diagRight = targetBoard[0] + targetBoard[4] + targetBoard[8];
        if (CheckWinCombo(diagRight, slotVal)) { return true; }

        string diagLeft = targetBoard[2] + targetBoard[4] + targetBoard[6];
        if (CheckWinCombo(diagLeft, slotVal)) { return true; }

        return false;
    }

    public bool CheckWinCombo(string combo, string slotVal) {
        return combo == slotVal + slotVal + slotVal;
    }

    private string ReadBoard() {
        return String.Join(",", boardData);
    }

    public List<string> GetBoard() {
        return boardData;
    }
}