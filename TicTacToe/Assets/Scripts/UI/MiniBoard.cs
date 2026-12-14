using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MiniBoard : MonoBehaviour {
    [SerializeField] private TMP_Text header;
    [SerializeField] private Transform slotsContainer;
    private List<GameObject> slotsText = new();

    private void Awake() {
        foreach (Transform child in slotsContainer) {
            slotsText.Add(child.GetChild(0).gameObject);
        }
    }

    public void SetBoard(List<string> boardData, string heading) {
        if (header != null) {
            header.text = heading;
        }

        for (int i = 0; i < boardData.Count; i++) {
            SetSlotText(i, boardData[i]);
        }
    }

    private void SetSlotText(int index, string text) {
        TMP_Text txt = slotsText[index].GetComponent<TMP_Text>();
        txt.text = text;
    }
}