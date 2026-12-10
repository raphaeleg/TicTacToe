using System;
using System.Collections.Generic;

[Serializable]
public struct MoveEvaluation {
    public int index;
    public int score;
    public int nodesVisited;

    public MoveEvaluation(int i, int s, int n) {
        index = i;
        score = s;
        nodesVisited = n;
    }
}

public struct AIDecisionReport {
    public int totalNodesVisited;
    public List<MoveEvaluation> rankedMoves;

    public AIDecisionReport(int totalNodes, List<MoveEvaluation> moves) {
        totalNodesVisited = totalNodes;
        rankedMoves = moves;
    }
}

public static class TicTacToeAI {
    private const int SCORE = 10;

    public static int GetBestMove(List<string> board) {
        AIDecisionReport report = EvaluateMoves(board);
        return report.rankedMoves.Count > 0 ? report.rankedMoves[0].index : -1;
    }

    public static AIDecisionReport EvaluateMoves(List<string> board) {
        int totalNodesVisited = 0;
        int sumOfMoveNodes = 0;
        var evaluations = new List<MoveEvaluation>();

        for (int i = 0; i < board.Count; i++) {
            if (!string.IsNullOrEmpty(board[i])) { continue; }

            // checking all possible actions
            int moveNodes = 0;
            board[i] = "X";
            int evalScore = Minimax(board, 0, false, int.MinValue, int.MaxValue, ref moveNodes);
            board[i] = "";

            evaluations.Add(new MoveEvaluation(i, evalScore, moveNodes));
            sumOfMoveNodes += moveNodes;
        }

        totalNodesVisited = sumOfMoveNodes;

        // Sanity check: totalNodesVisited = sum of every candidate move nodes
        // if (totalNodesVisited != sumOfMoveNodes) {
        //     UnityEngine.Debug.LogWarning($"Node count mismatch: total={totalNodesVisited}, sum={sumOfMoveNodes}");
        // }

        evaluations.Sort((a, b) => {
            int scoreCompare = b.score.CompareTo(a.score);
            return scoreCompare != 0 ? scoreCompare : a.index.CompareTo(b.index);
        });

        return new AIDecisionReport(totalNodesVisited, evaluations);
    }

    // recursion with tracking depth
    private static int Minimax(
        List<string> board,
        int depth,
        bool isMaximizing,
        int alpha,
        int beta,
        ref int nodesVisited) {
        nodesVisited++;

        if (BoardManager.Instance.CheckWin("X", board)) { return SCORE - depth; }
        if (BoardManager.Instance.CheckWin("O", board)) { return depth - SCORE; }
        if (BoardManager.Instance.IsTie(board)) { return 0; }

        if (isMaximizing) {
            int maxEval = int.MinValue;

            for (int i = 0; i < board.Count; i++) {
                if (!string.IsNullOrEmpty(board[i])) { continue; }

                board[i] = "X";
                int eval = Minimax(board, depth + 1, false, alpha, beta, ref nodesVisited);
                board[i] = "";

                if (eval > maxEval) { maxEval = eval; }
                if (eval > alpha) { alpha = eval; }

                if (beta <= alpha) { break; }
            }

            return maxEval;
        } else {
            int minEval = int.MaxValue;

            for (int i = 0; i < board.Count; i++) {
                if (!string.IsNullOrEmpty(board[i])) { continue; }

                board[i] = "O";
                int eval = Minimax(board, depth + 1, true, alpha, beta, ref nodesVisited);
                board[i] = "";

                if (eval < minEval) { minEval = eval; }
                if (eval < beta) { beta = eval; }

                if (beta <= alpha) { break; }
            }

            return minEval;
        }
    }
}