using System;
using System.Collections;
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

        private TrialContext _context;

        [SerializeField] private TrialComposer composer;

        private TrialState _currentState =  TrialState.None;
        //public TrialState CurrentState => _currentState;
        
        [SerializeField] private CharacterSpawner characterSpawner;
        
        [SerializeField] private float delayAfterTrialUpdate = 1f;
        
        public event Action<TrialState> OnStateChanged;
        
        private void Awake()
        {
            composer ??= GetComponent<TrialComposer>();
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
            UpdateTrialState();
        }

        private void UpdateTrialState()
        {
            StartCoroutine(UpdateTrialStateAfterDelay());
        }

        private IEnumerator UpdateTrialStateAfterDelay() //Update the trial state
        {
            Debug.Log("Entered update trial state: " +  _currentState);
            yield return new WaitForSeconds(delayAfterTrialUpdate); //Delay at the end of every state, could be changed to delay at the start of every state if needed
            Debug.Log("Delay finished, updating trial state: " +  _currentState);
            _currentState++;
            
            switch (_currentState)
            {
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
                default:
                    Debug.LogWarning($"TrialEventManager: Unhandled trial state {_currentState}");
                    break;
            }
            Debug.Log("TrialEventManager ended current state: " + _currentState);
            OnStateChanged?.Invoke(_currentState);
        }

        private void PreparationState() //Transition to the preparation state, where the trial is being set up
        {
            _context = composer.ComposeTrialContext(); //Will set all the required info in the context, such as the character to spawn, the accusation to present, and the outcome to play
            Debug.Log("TrialEventManager: Preparing trial with character ID: " + _context.characterData.characterId);
            UpdateTrialState();
        }

        private void SpawningDefendantState()
        {
            characterSpawner.SpawnCharacter(_context.characterData.characterPrefab);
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