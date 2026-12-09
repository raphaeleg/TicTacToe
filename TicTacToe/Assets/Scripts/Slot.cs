using UnityEngine;
using TMPro;

public enum SlotState {X, O, BLANK};

public class Slot : MonoBehaviour
{
    private SlotState state = SlotState.BLANK;
    private TMP_Text txt;
    [SerializeField] private int id = 0;

    private void Awake() {
        txt = this.gameObject.transform.GetChild(0).GetComponent<TMP_Text>();
    }

    private void Start() {
        EventManager.TriggerEvent("RegisterSlot", this);
    }

    public int GetID() {
        return id;
    }

    public string GetSlotValue(){
        return txt.text;
    }

    public void ClickSlot() {
        EventManager.TriggerEvent("SlotClicked", id);        
    }

    public void SetState(SlotState s) {
        state = s;
        switch (s) {
            case SlotState.O:
                txt.text = "O";
                break;            
            case SlotState.X:
                txt.text = "X";
                break;            
            default:
                txt.text = "";
                break;            
        } 
    }
}
