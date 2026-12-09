using UnityEngine;

public class ResetBtn : MonoBehaviour
{
    public void ResetClick() {
        EventManager.TriggerEvent("ResetGame"); 
    }
}
