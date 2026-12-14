using UnityEngine;

public class BtnUtilities : MonoBehaviour
{
    public void ResetClick() {
        EventManager.TriggerEvent("ResetGame"); 
    }

    public void QuitClick() {
        Application.Quit();
    }
}
