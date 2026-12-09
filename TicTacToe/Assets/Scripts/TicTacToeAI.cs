using System;
using System.Collections.Generic;

public static class TicTacToeAI
{
    private const int SCORE = 10;
    public static int GetBestMove(List<string> board, string aiVal, string playerVal) {
        int bestScore = int.MinValue;
        int bestMove = -1;
        int alpha = int.MinValue;
        int beta = int.MaxValue;

        for (int i = 0; i < board.Count; i++) {
            if (!string.IsNullOrEmpty(board[i])) { continue; }

            // checking all possible actions
            board[i] = aiVal;
            int score = Minimax(board, 0, false, aiVal, playerVal, alpha, beta);    // maximise AI moves
            board[i] = "";

            if (score > bestScore) {
                bestScore = score;
                bestMove = i;
            }

            if (bestScore > alpha) {
                alpha = bestScore;
            }
        }

        return bestMove;
    }

    // recursion with tracking depth
    private static int Minimax(List<string> board, int depth, bool isMaximizing, string aiVal, string playerVal, int alpha, int beta)
    {
        if (CheckWin(board, aiVal)) { return SCORE - depth; }
        if (CheckWin(board, playerVal)) { return depth - SCORE; }
        if (IsBoardFull(board)) { return 0; }

        if (isMaximizing) {
            int maxEval = int.MinValue;

            for (int i = 0; i < board.Count; i++) {
                if (!string.IsNullOrEmpty(board[i])) { continue; }

                board[i] = aiVal;
                int eval = Minimax(board, depth + 1, false, aiVal, playerVal, alpha, beta);
                board[i] = "";

                if (eval > maxEval) { maxEval = eval; }
                if (eval > alpha) { alpha = eval; }

                if (beta <= alpha) { break; } // Beta prune
            }

            return maxEval;
        } else
        {
            int minEval = int.MaxValue;

            for (int i = 0; i < board.Count; i++) {
                if (!string.IsNullOrEmpty(board[i])) { continue; }

                board[i] = playerVal;
                int eval = Minimax(board, depth + 1, true, aiVal, playerVal, alpha, beta);
                board[i] = "";

                if (eval < minEval) { minEval = eval; }
                if (eval < beta) { beta = eval; }

                if (beta <= alpha) { break; } // Alpha prune
            }

            return minEval;
        }
    }

    private static bool IsBoardFull(List<string> board) {
        for (int i = 0; i < board.Count; i++) {
            if (string.IsNullOrEmpty(board[i])) { return false; }
        }
        return true;
    }

    // from BoardManager
    private static bool CheckWin(List<string> board, string slotVal) {
        for (int i = 0; i < 3; i++) {
            int rowStart = i * 3;
            string row = board[rowStart] + board[rowStart + 1] + board[rowStart + 2];
            if (CheckWinCombo(row, slotVal)) { return true; }

            string col = board[i] + board[i + 3] + board[i + 6];
            if (CheckWinCombo(col, slotVal)) { return true; }
        }

        string diagRight = board[0] + board[4] + board[8];
        if (CheckWinCombo(diagRight, slotVal)) { return true; }

        string diagLeft = board[2] + board[4] + board[6];
        if (CheckWinCombo(diagLeft, slotVal)) { return true; }

        return false;
    }

    private static bool CheckWinCombo(string combo, string slotVal) {
        return combo == slotVal + slotVal + slotVal;
    }
}