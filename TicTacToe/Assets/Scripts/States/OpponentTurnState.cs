using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class OpponentTurnState : State
{
    private const SlotState AssignedState = SlotState.X;

    protected override void OnEnter() {
        List<string> snapshot = new List<string>(BoardManager.Instance.GetBoard());
        AIDecisionReport report = TicTacToeAI.EvaluateMoves(snapshot);

        if (report.rankedMoves.Count > 0) {
            AIDecisionReport top3Report = new AIDecisionReport(
                report.totalNodesVisited,
                report.rankedMoves.Take(3).ToList()
            );


            EventManager.TriggerEvent("Top3OpponentMoves", top3Report);
            EventManager.TriggerEvent("OpponentMove", report.rankedMoves[0].index);
        }

        if (sc != null) {
            sc.ChangeState(sc.playerState);
        }
    }

    protected override void OnExit()
    {
    }
}