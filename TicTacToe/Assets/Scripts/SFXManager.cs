using System;
using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;
    [SerializeField] private AudioSource sfxObj;
    [SerializeField] private AudioClip click;
    [SerializeField] private AudioClip lose;
    [SerializeField] private AudioClip win;
    #region EventListener
    private Dictionary<string, Action<object>> SubscribedEvents;

    private void Awake() {
        if (Instance != null && Instance != this) {
			Destroy(gameObject);
			return;
		}
		Instance = this;
        SubscribedEvents = new Dictionary<string, Action<object>> {
            { "RegisterSlot", PlayClick },
            { "OpponentMove", PlayClick },
            { "ResetGame", PlayClick },
            { "GameWin", EndSFX },
        };
    }

    private void OnEnable() {
        foreach (var pair in SubscribedEvents) {
            EventManager.StartListening(pair.Key, pair.Value);
        }
    }

    private void OnDisable() {
        foreach (var pair in SubscribedEvents) {
            EventManager.StopListening(pair.Key, pair.Value);
        }
    }
    #endregion

    private void PlayClick(object _) {
        PlaySFXClip(click);
    }

    private void EndSFX(object obj) {
        if (obj is SlotState s) {
            if (s == SlotState.O){
                PlaySFXClip(win);
            }
            else {
                PlaySFXClip(lose);
            }
        }
    }

    private void PlaySFXClip(AudioClip audio) {
        AudioSource audioSource = Instantiate(sfxObj, transform);
        audioSource.clip = audio;
        audioSource.volume = VolumeController.GetVolume();
        audioSource.Play();

        float clipLen = audioSource.clip.length;
        Destroy(audioSource.gameObject, clipLen);
    }
}
