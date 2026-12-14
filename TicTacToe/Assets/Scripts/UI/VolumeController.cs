using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    public static VolumeController Instance;
    [SerializeField] private Image icon;
    [SerializeField] private List<Sprite> imgs;
    [SerializeField] private Slider slider;
    private static float vol = 0.0f;
    private static bool isMute = false;
    private const float LOWVOL_THRESHOLD = 0.01f;
    private const float HIGHVOL_THRESHOLD = 0.6f;

    private void Awake() {
        if (Instance != null && Instance != this) {
			Destroy(gameObject);
			return;
		}
		Instance = this;
    }

    private void Start() {
        isMute = false;
        VolChange(slider.value);
    }

    public void ToggleMute() {
        if (!isMute) { SetMute(); }
        else { SetUnMute(); }
    }

    public void SliderValChange() {
        VolChange(slider.value);
    }

    private void VolChange(float v) {
        if (isMute && v < LOWVOL_THRESHOLD) { return; }
        vol = v;
        if (isMute && v > LOWVOL_THRESHOLD) { SetUnMute(); }
        else { SetIcon(v); }
    }

    private void SetMute() {
        isMute = true;
        slider.value = 0.0f;
        icon.sprite = imgs[0];
    }

    private void SetUnMute() {
        isMute = false;
        slider.value = vol;
        SetIcon(vol);
    }

    private void SetIcon(float v) {
        Sprite setimg = imgs[1];
        if (v < LOWVOL_THRESHOLD) {
            setimg = imgs[0];
        } else if (v > HIGHVOL_THRESHOLD) {
            setimg = imgs[2];
        }

        icon.sprite = setimg;
    }

    public static float GetVolume() { return isMute ? 0.0f : vol; }
}
