using System;
using UnityEngine;
using GuillotineSim.Scripts.DataModels;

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

        private TrialState _currentState;
        //public TrialState CurrentState => _currentState;
        
        [SerializeField] private TrialContext context;
        
        [SerializeField] private CharacterSpawner characterSpawner;
        
        public event Action<TrialState> OnStateChanged;
        
        private void Awake()
        {
            composer ??= GetComponent<TrialComposer>();
            context ??= GetComponent<TrialContext>();
            characterSpawner ??= GetComponent<CharacterSpawner>();
        }

        private void OnEnable()
        {
            characterSpawner.OnCharacterSpawned += UpdateTrialState;
        }

        private void OnDisable()
        {
            characterSpawner.OnCharacterSpawned -= UpdateTrialState;
        }

        private void Start()
        {
            UpdateTrialState(TrialState.PreparingTrial);
        }

        public void UpdateTrialState(TrialState newState) //Update the trial state
        {
            if (_currentState == newState) return;
            _currentState = newState;
            OnStateChanged?.Invoke(_currentState);
            
            switch (_currentState)
            {
                case TrialState.None:
                    break;
                case TrialState.PreparingTrial:
                    PreparationState();
                    break;
                case TrialState.SpawningDefendant:
                    SpawningDefendantState();
                    break;
                case TrialState.DefendantEntrance:
                    DefendantEntranceState();
                    break;
                case TrialState.PresentingAccusation:
                    PresentingAccusationState();
                        break;
                case TrialState.Voting:
                    VotingState();
                    break;
                case TrialState.DecisionPause:
                    DecisionPauseState();
                    break;
                case TrialState.AnnouncingDecision:
                    AnnouncingDecisionState();
                    break;
                case TrialState.PlayingOutcome:
                    PlayingOutcomeState();
                    break;
                case TrialState.CleaningUp:
                    CleaningUpState();
                    break;
                case TrialState.Cooldown:
                    CooldownState();
                    break;
            }
        }

        private void PreparationState() //Transition to the preparation state, where the trial is being set up
        {
        }

        private void SpawningDefendantState()
        {
            characterSpawner.SpawnCharacter(context);
        }
        
        private void DefendantEntranceState()
        {
            
        }
        
        private void PresentingAccusationState()
        {
            
        }
        
        private void VotingState()
        {
            
        }
        
        private void DecisionPauseState()
        {
            
        }
        
        private void AnnouncingDecisionState()
        {
            
        }
        
        private void PlayingOutcomeState()
        {
            
        }
        
        private void CleaningUpState()
        {
            
        }
        
        private void CooldownState()
        {
            
        }
    }
}