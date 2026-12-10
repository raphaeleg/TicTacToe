using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AIDecisionReportUI : MonoBehaviour {
    [Header("References")]
    [SerializeField] private TMP_Text branchesComputed;
    [SerializeField] private GameObject miniBoardsPrefab;
    private List<GameObject> spawnedMiniBoards = new();

    [Header("Data")]
    private List<string> boardDataSnapshot = new();
    private List<MoveEvaluation> top3Moves = new();

    #region EventListener
    private Dictionary<string, Action<object>> subscribedEvents;

    private void Awake() {
        subscribedEvents = new Dictionary<string, Action<object>> {
            { "UpdatedBoard", Event_UpdateSnapshot },
            { "Top3OpponentMoves", Event_UpdateHistory },
            { "GameWin", Event_GameWin },
            { "ResetGame", Event_ResetGame },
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
        DestroyMiniBoards();
    }

    private void Event_ResetGame(object _) {
        DestroyMiniBoards();
    }

    private void Event_GameWin(object obj) {
        // If it's a tie, naturally no moves to evaluate
        if (obj is SlotState outcome && outcome == SlotState.BLANK) {
            DestroyMiniBoards();
        }
    }

    private void DestroyMiniBoards() {
        foreach (Transform child in transform) {
            Destroy(child.gameObject);
        }
        spawnedMiniBoards.Clear();
        top3Moves.Clear();
        if (branchesComputed != null) {
            branchesComputed.text = "";
        }
    }

    private void Event_UpdateSnapshot(object obj) {
        if (obj is not List<string> board) { return; }
        boardDataSnapshot = new List<string>(board);
    }

    private void Event_UpdateHistory(object obj) {
        if (obj is not AIDecisionReport report) { return; }

        List<MoveEvaluation> ranked = report.rankedMoves ?? new List<MoveEvaluation>();
        top3Moves = new(ranked);

        if (branchesComputed != null) {
            branchesComputed.text =
                $"Total Nodes Visited: {report.totalNodesVisited}\n" +
                $"Top Move Nodes Visited: {ranked[0].nodesVisited}";
        }

        for (int i = 0; i < ranked.Count; i++) {
            if (i >= spawnedMiniBoards.Count) {
                spawnedMiniBoards.Add(Instantiate(miniBoardsPrefab, transform));
            }

            GameObject miniBoardObj = spawnedMiniBoards[i];
            miniBoardObj.SetActive(true);

            List<string> newBoard = new List<string>(boardDataSnapshot);
            newBoard[ranked[i].index] = "X";

            miniBoardObj.GetComponent<MiniBoard>().SetBoard(
                newBoard,
                $"Score: {ranked[i].score}\nNodes Visited: {ranked[i].nodesVisited}"
            );
        }

        for (int i = ranked.Count; i < spawnedMiniBoards.Count; i++) {
            spawnedMiniBoards[i].SetActive(false);
        }
    }
}