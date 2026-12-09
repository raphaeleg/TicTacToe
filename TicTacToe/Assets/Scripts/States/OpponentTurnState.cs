using System.Collections.Generic;
using UnityEngine;

public class OpponentTurnState : State
{
    private const SlotState AssignedState = SlotState.X;

    protected override void OnEnter() {
        List<string> snapshot = new List<string>(BoardManager.Instance.GetBoard());
        int chosenIndex = TicTacToeAI.GetBestMove(snapshot, "X", "O");

        EventManager.TriggerEvent("OpponentMove", chosenIndex);

        if (sc != null)
        {
            sc.ChangeState(sc.playerState);
        }
    }

    protected override void OnExit()
    {
    }
}