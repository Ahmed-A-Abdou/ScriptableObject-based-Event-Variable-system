using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Runs one <see cref="GameStateVariable"/> in the scene: when a new state is requested it exits the old
/// state, then enters the new one, in that order, in the same frame.
/// If a state's enter or exit asks for another switch, that switch waits until the current one finishes,
/// so transitions never interleave and none are lost.
/// </summary>
public class SOStateMachine : MonoBehaviour
{
    [SerializeField] private GameStateVariable machine;

    [Tooltip("Optional. Raised after every switch, once the new state has been entered.")]
    [SerializeField] private UnityEvent onSwitched;

    private readonly Queue<(SOGameState from, SOGameState to)> _pending = new Queue<(SOGameState, SOGameState)>();
    private bool _switching;

    private void OnEnable() => machine.ChangeRequested += OnChangeRequested;

    private void OnDisable() => machine.ChangeRequested -= OnChangeRequested;

    private void Start()
    {
        machine.ResetValue();
        if (machine.DefaultState != null) machine.SetState(machine.DefaultState);
    }

    // State assets outlive the scene. Leave the current state cleanly so it isn't still marked active
    // when the next scene (or the next Play session) starts the machine again.
    private void OnDestroy()
    {
        if (machine == null) return;
        if (machine.Current != null) machine.Current.Exit();
        machine.ResetValue();
    }

    private void OnChangeRequested(SOGameState from, SOGameState to)
    {
        _pending.Enqueue((from, to));
        if (_switching) return; // a state's Enter/Exit asked for a switch: finish this one first

        _switching = true;
        while (_pending.Count > 0)
        {
            (SOGameState previous, SOGameState next) = _pending.Dequeue();
            if (previous != null) previous.Exit();
            if (next != null) next.Enter();
            onSwitched.Invoke();
        }
        _switching = false;
    }
}
