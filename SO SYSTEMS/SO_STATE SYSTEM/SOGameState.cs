using System;
using UnityEngine;

/// <summary>
/// One state of the game (Menu, Playing, Paused...) as an asset. It knows which machine it belongs to,
/// so a button's UnityEvent can switch to it with <see cref="Switch"/> without referencing the machine.
/// Listeners hear <see cref="Entered"/> and <see cref="Exited"/>; the state itself does nothing else.
/// </summary>
[CreateAssetMenu(menuName = "SO States/Game State")]
public class SOGameState : ScriptableObject
{
    [Tooltip("The machine this state belongs to. Switch() asks this machine to change to this state.")]
    [SerializeField] private GameStateVariable machine;

    [TextArea]
    [SerializeField] private string description = "What happens in this state";

    /// <summary>Raised after the machine has entered this state.</summary>
    public event Action<SOGameState> Entered;

    /// <summary>Raised when the machine leaves this state, before the next one is entered.</summary>
    public event Action<SOGameState> Exited;

    /// <summary>True between Enter and Exit. Lets late listeners know they joined mid-state.</summary>
    public bool IsActive { get; private set; }

    public GameStateVariable Machine => machine;

    public string Description => description;

    /// <summary>Ask this state's machine to switch to it. Safe to call from a UnityEvent.</summary>
    public void Switch()
    {
        if (machine == null)
        {
            Debug.LogError($"{name} has no machine assigned, so it can't switch to itself.", this);
            return;
        }
        machine.SetState(this);
    }

    // Only the machine calls these, so a state can't be entered without the machine knowing.
    internal void Enter()
    {
        IsActive = true;
        Entered?.Invoke(this);
    }

    internal void Exit()
    {
        if (!IsActive) return;
        IsActive = false;
        Exited?.Invoke(this);
    }

    // Assets keep their fields between Play sessions in the editor; start every session inactive.
    private void OnEnable() => IsActive = false;
}
