using System;
using System.Collections.Generic;
using UnityEngine;

namespace GuillotineSim.Scripts.UI
{
    /// <summary>
    /// Coordinates the Judge's animation, sound effect, and dialogue presentation.
    /// Trial state ownership remains in TrialEventManager.
    /// </summary>
    public sealed class JudgePresenter : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private Animator judgeAnimator;
        [SerializeField] private TypewriterDialogue typewriterDialogue;
        [SerializeField] private AudioSource soundEffectSource;

        [Header("Presentation Settings")]
        [SerializeField] private JudgePresentationSettings introduceDefendant =
            new JudgePresentationSettings("IntroduceCharacter");
        [SerializeField] private JudgePresentationSettings presentAccusation =
            new JudgePresentationSettings("PresentAccusation");
        [SerializeField] private JudgePresentationSettings reactToDefence =
            new JudgePresentationSettings("ListenToDefence");
        [SerializeField] private JudgePresentationSettings callForVote =
            new JudgePresentationSettings("CallForVote");
        [SerializeField] private JudgePresentationSettings announceGuilty =
            new JudgePresentationSettings("AnnounceGuilty");
        [SerializeField] private JudgePresentationSettings announceNotGuilty =
            new JudgePresentationSettings("AnnounceNotGuilty");
        [SerializeField] private JudgePresentationSettings silenceCrowd =
            new JudgePresentationSettings("SilenceCrowd");
        [SerializeField] private JudgePresentationSettings gavelHit =
            new JudgePresentationSettings("GavelHit");

        [Header("Idle")]
        [SerializeField] private string idleTrigger = "Idle";

        private readonly HashSet<int> _availableTriggerHashes = new HashSet<int>();
        private readonly HashSet<string> _reportedMissingTriggers = new HashSet<string>();
        private int? _lastSetTriggerHash;
        private bool _presentationActive;

        /// <summary>
        /// Raised after the latest requested presentation has revealed and held its text.
        /// Replaced/canceled presentations do not raise this event.
        /// </summary>
        public event Action PresentationCompleted;

        public bool IsPresenting => _presentationActive;

        private void Awake()
        {
            if (judgeAnimator == null)
            {
                judgeAnimator = GetComponent<Animator>();
            }

            if (typewriterDialogue == null)
            {
                typewriterDialogue = GetComponentInChildren<TypewriterDialogue>(true);
            }

            CacheAnimatorTriggers();
        }

        private void OnEnable()
        {
            if (typewriterDialogue != null)
            {
                typewriterDialogue.DialogueCompleted += HandleDialogueCompleted;
            }
        }

        private void OnDisable()
        {
            if (typewriterDialogue != null)
            {
                typewriterDialogue.DialogueCompleted -= HandleDialogueCompleted;
                typewriterDialogue.Cancel();
            }

            if (soundEffectSource != null)
            {
                soundEffectSource.Stop();
            }

            _presentationActive = false;
        }

        public void IntroduceDefendant(string introductionText)
        {
            BeginPresentation(introductionText, introduceDefendant);
        }

        public void PresentAccusation(string accusationText)
        {
            BeginPresentation(accusationText, presentAccusation);
        }

        public void ReactToDefence(string reactionText)
        {
            BeginPresentation(reactionText, reactToDefence);
        }

        public void CallForVote(string votingText)
        {
            BeginPresentation(votingText, callForVote);
        }

        public void AnnounceDecision(TrialDecision decision, string decisionText)
        {
            JudgePresentationSettings settings = decision == TrialDecision.Guilty
                ? announceGuilty
                : announceNotGuilty;

            BeginPresentation(decisionText, settings);
        }

        public void SilenceCrowd(string optionalText = "")
        {
            BeginPresentation(optionalText, silenceCrowd);
        }

        public void StrikeGavel(string optionalText = "")
        {
            BeginPresentation(optionalText, gavelHit);
        }

        /// <summary>
        /// Cancels the current presentation without publishing PresentationCompleted.
        /// </summary>
        public void CancelPresentation(bool clearDialogue = false)
        {
            if (typewriterDialogue != null)
            {
                typewriterDialogue.Cancel(clearDialogue);
            }

            if (soundEffectSource != null)
            {
                soundEffectSource.Stop();
            }

            _presentationActive = false;
            TrySetAnimatorTrigger(idleTrigger);
        }

        /// <summary>
        /// Sets a trigger only when it exists and is actually a Trigger parameter.
        /// Returns false instead of causing Animator errors for prototype controllers.
        /// </summary>
        public bool TrySetAnimatorTrigger(string triggerName)
        {
            if (judgeAnimator == null || string.IsNullOrWhiteSpace(triggerName))
            {
                return false;
            }

            int triggerHash = Animator.StringToHash(triggerName);
            if (!_availableTriggerHashes.Contains(triggerHash))
            {
                if (_reportedMissingTriggers.Add(triggerName))
                {
                    Debug.LogWarning(
                        $"{nameof(JudgePresenter)} on '{name}': Animator trigger " +
                        $"'{triggerName}' is not present. The presentation will continue without it.",
                        this);
                }

                return false;
            }

            if (_lastSetTriggerHash.HasValue)
            {
                judgeAnimator.ResetTrigger(_lastSetTriggerHash.Value);
            }

            judgeAnimator.SetTrigger(triggerHash);
            _lastSetTriggerHash = triggerHash;
            return true;
        }

        private void BeginPresentation(string text, JudgePresentationSettings settings)
        {
            if (settings == null)
            {
                Debug.LogError($"{nameof(JudgePresenter)} on '{name}' has missing presentation settings.", this);
                return;
            }

            if (typewriterDialogue == null)
            {
                Debug.LogError(
                    $"{nameof(JudgePresenter)} on '{name}' requires a {nameof(TypewriterDialogue)} reference.",
                    this);
                return;
            }

            // A public presentation request explicitly replaces any presentation in progress.
            if (_presentationActive)
            {
                typewriterDialogue.Cancel();

                if (soundEffectSource != null)
                {
                    soundEffectSource.Stop();
                }
            }

            _presentationActive = true;
            TrySetAnimatorTrigger(settings.AnimatorTrigger);
            PlaySoundEffect(settings.OneShotSound);

            bool started = typewriterDialogue.Present(
                text,
                settings.CharactersPerSecond,
                settings.CharactersPerBlip,
                settings.CompletedTextHoldDuration);

            if (!started)
            {
                _presentationActive = false;

                if (soundEffectSource != null)
                {
                    soundEffectSource.Stop();
                }
            }
        }

        private void PlaySoundEffect(AudioClip clip)
        {
            if (soundEffectSource == null || clip == null)
            {
                return;
            }

            soundEffectSource.Stop();
            soundEffectSource.PlayOneShot(clip);
        }

        private void HandleDialogueCompleted()
        {
            if (!_presentationActive)
            {
                return;
            }

            _presentationActive = false;
            TrySetAnimatorTrigger(idleTrigger);
            PresentationCompleted?.Invoke();
        }

        private void CacheAnimatorTriggers()
        {
            _availableTriggerHashes.Clear();

            if (judgeAnimator == null)
            {
                return;
            }

            foreach (AnimatorControllerParameter parameter in judgeAnimator.parameters)
            {
                if (parameter.type == AnimatorControllerParameterType.Trigger)
                {
                    _availableTriggerHashes.Add(parameter.nameHash);
                }
            }
        }
    }
}
