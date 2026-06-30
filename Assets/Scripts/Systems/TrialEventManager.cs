using System;
using UnityEngine;

namespace GuillotineSim.Scripts.Systems
{
    /// <summary>
    /// Future central state machine for trial flow and outcome authority.
    /// </summary>
    public class TrialEventManager : MonoBehaviour
    {
        // TODO: Own the authoritative trial state transitions for host/server-driven gameplay.
        // TODO: Decide trial outcomes from validated state, never from player-side classes.
        // TODO: Coordinate IDs for characters, accusations, and outcomes loaded from JSON content.

        [SerializeField] private TrialComposer composer;
        
        private TrialState _currentState = TrialState.None;
        //public TrialState CurrentState => _currentState;
        
        public event Action<TrialState> OnStateChanged;
        
        private void Awake()
        {
            if (!composer) return;
            
            Debug.LogWarning("TrialEventManager empty, trying to getting the reference from the object itself.");
            composer = GetComponent<TrialComposer>();
        }

        private void Start()
        {
            composer.ComposeTrial();
        }

        public void UpdateTrialState(TrialState newState) //Manually sets the trial state
        {
            _currentState = newState;
            OnStateChanged?.Invoke(_currentState);
        }

        private void UpdateTrialState() //Automatic update for trial state, sets the state as the next for current one by default
        {
            _currentState++;
            OnStateChanged?.Invoke(_currentState);
        }
    }
}
