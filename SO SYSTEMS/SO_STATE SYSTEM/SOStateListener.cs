using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Lets a GameObject react to states from the Inspector: for each state it cares about, a UnityEvent on
/// enter and on exit. The object never references the machine or other objects, only the state assets.
/// </summary>
public class SOStateListener : MonoBehaviour
{
    [Serializable]
    public class StateResponse
    {
        public SOGameState state;
        public UnityEvent onEnter;
        public UnityEvent onExit;

        [Tooltip("Keep listening while this GameObject is disabled (for example, a menu that enables itself).")]
        public bool listenWhenDisabled;

        [TextArea] public string note = "What this object does in this state";

        internal Action<SOGameState> enterHandler;
        internal Action<SOGameState> exitHandler;
        internal bool subscribed;
    }

    [SerializeField] private List<StateResponse> responses = new List<StateResponse>();

    [Tooltip("If a state is already active when this object enables, run its onEnter straight away.")]
    [SerializeField] private bool catchUpOnEnable = true;

    private void Awake()
    {
        // Objects that listen while disabled have to be subscribed before they're ever enabled.
        foreach (StateResponse r in responses)
            if (r.listenWhenDisabled) Subscribe(r);
    }

    private void OnEnable()
    {
        foreach (StateResponse r in responses)
        {
            Subscribe(r);
            if (catchUpOnEnable && r.state != null && r.state.IsActive) r.onEnter.Invoke();
        }
    }

    private void OnDisable()
    {
        foreach (StateResponse r in responses)
            if (!r.listenWhenDisabled) Unsubscribe(r);
    }

    private void OnDestroy()
    {
        foreach (StateResponse r in responses) Unsubscribe(r);
    }

    private static void Subscribe(StateResponse r)
    {
        if (r.subscribed || r.state == null) return;
        r.enterHandler ??= _ => r.onEnter.Invoke();
        r.exitHandler ??= _ => r.onExit.Invoke();
        r.state.Entered += r.enterHandler;
        r.state.Exited += r.exitHandler;
        r.subscribed = true;
    }

    private static void Unsubscribe(StateResponse r)
    {
        if (!r.subscribed || r.state == null) return;
        r.state.Entered -= r.enterHandler;
        r.state.Exited -= r.exitHandler;
        r.subscribed = false;
    }
}
