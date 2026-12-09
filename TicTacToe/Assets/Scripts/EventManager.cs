using System;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : MonoBehaviour {
	public static EventManager Instance = null;
	public static Dictionary<string, Action<object>> eventDictionary = new Dictionary<string, Action<object>>();

	// Singleton
	void Awake() {
		if (Instance != null && Instance != this) {
			Destroy(gameObject);
			return;
		}
		Instance = this;
		if (eventDictionary == null) {
			eventDictionary = new Dictionary<string, Action<object>>();
		}
	}

	public static void StartListening(string eventName, Action<object> listener) {
		if (eventDictionary.TryGetValue(eventName, out Action<object> thisEvent)) {
			thisEvent += listener;
			eventDictionary[eventName] = thisEvent;
		}
		else {
			eventDictionary.Add(eventName, listener);
		}
	}

	public static void StopListening(string eventName, Action<object> listener) {
		if (eventDictionary.TryGetValue(eventName, out Action<object> thisEvent)) {
			thisEvent -= listener;
			eventDictionary[eventName] = thisEvent;
		}
	}

	public static void TriggerEvent(string eventName, object payload = null) {
		if (eventDictionary.TryGetValue(eventName, out Action<object> thisEvent)) {
			thisEvent?.Invoke(payload);
		}
	}
}