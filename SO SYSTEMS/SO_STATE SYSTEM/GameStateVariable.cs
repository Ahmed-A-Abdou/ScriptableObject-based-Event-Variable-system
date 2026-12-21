using System;
using UnityEngine;

/// <summary>
/// The current state of one state machine, shared as an asset. Anything can read <see cref="Current"/>
/// or ask for a change with <see cref="SetState"/>; only the <see cref="SOStateMachine"/> in the scene
/// actually runs the exit and enter.
/// </summary>
[CreateAssetMenu(menuName = "SO States/State Machine (current state)")]
public class GameStateVariable : ScriptableVariable
{
    [Tooltip("The state the machine starts in when the scene starts.")]
    [SerializeField] private SOGameState defaultValue;

    public SOGameState Current { get; private set; }

    /// <summary>Raised when a different state is requested: (from, to). The machine listens to this.</summary>
    public event Action<SOGameState, SOGameState> ChangeRequested;

    public SOGameState DefaultState => defaultValue;

    /// <summary>Request a switch. Asking for the state that's already current does nothing.</summary>
    public void SetState(SOGameState next) => Request(next, force: false);

    /// <summary>Request a switch even to the current state (it exits and re-enters).</summary>
    public void ForceSetState(SOGameState next) => Request(next, force: true);

    private void Request(SOGameState next, bool force)
    {
        if (!force && next == Current) return;
        SOGameState previous = Current;
        Current = next;
        ChangeRequested?.Invoke(previous, next);
    }

    public override void ResetValue() => Current = null;

    private void OnEnable() => Current = null;
}
