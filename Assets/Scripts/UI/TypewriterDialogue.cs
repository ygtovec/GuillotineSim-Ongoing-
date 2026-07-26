using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace GuillotineSim.Scripts.UI
{
    /// <summary>
    /// Reveals dialogue and supplies non-verbal vocal blips.
    /// It has no knowledge of the trial flow or the meaning of the dialogue.
    /// </summary>
    public sealed class TypewriterDialogue : MonoBehaviour
    {
        [Header("UI Toolkit")]
        [SerializeField] private UIDocument uidDocument;
        [SerializeField] private string dialoguePanelElementName = "JudgeDialoguePanel";
        [SerializeField] private string dialogueLabelElementName = "DialogueLabel";

        [Header("Gibberish Voice")]
        [SerializeField] private AudioSource voiceSource;
        [SerializeField] private AudioClip[] vocalBlips;
        [SerializeField, Min(0.01f)] private float minimumPitch = 0.9f;
        [SerializeField, Min(0.01f)] private float maximumPitch = 1.1f;

        private Coroutine _presentationCoroutine;
        private int _lastBlipIndex = -1;
        private float _pitchBeforePresentation = 1f;
        private bool _isPresenting;

        private VisualElement _dialoguePanel;
        private Label _dialogueLabel;
        private string _displayedText = string.Empty;
        private bool _reportedMissingDocument;
        private bool _reportedMissingRoot;
        private bool _reportedMissingPanel;
        private bool _reportedMissingLabel;

        /// <summary>
        /// Raised only when the reveal and completed-text hold both finish naturally.
        /// Cancellation does not raise this event.
        /// </summary>
        public event Action DialogueCompleted;

        public bool IsPresenting => _isPresenting;

        private void OnEnable()
        {
            RefreshUIReferences();
        }

        private void OnDisable()
        {
            Cancel();
        }

        /// <summary>
        /// Starts a new automatic presentation, cancelling the current one if needed.
        /// Speed is expressed in visible characters per second.
        /// </summary>
        public bool Present(
            string text,
            float charactersPerSecond,
            int charactersPerBlip,
            float completedTextHoldDuration)
        {
            Cancel();

            if (!EnsureUIReferences())
            {
                return false;
            }

            if (voiceSource != null)
            {
                _pitchBeforePresentation = voiceSource.pitch;
            }

            _isPresenting = true;
            _displayedText = string.Empty;
            _dialogueLabel.text = _displayedText;
            SetPanelVisible(true);

            _presentationCoroutine = StartCoroutine(PresentationRoutine(
                text ?? string.Empty,
                Mathf.Max(0.01f, charactersPerSecond),
                Mathf.Max(1, charactersPerBlip),
                Mathf.Max(0f, completedTextHoldDuration)));
            return true;
        }

        /// <summary>
        /// Stops the active reveal without reporting successful completion.
        /// </summary>
        public void Cancel(bool clearText = false)
        {
            if (_presentationCoroutine != null)
            {
                StopCoroutine(_presentationCoroutine);
                _presentationCoroutine = null;
            }

            if (voiceSource != null)
            {
                voiceSource.Stop();

                if (_isPresenting)
                {
                    voiceSource.pitch = _pitchBeforePresentation;
                }
            }

            _isPresenting = false;

            if (clearText)
            {
                _displayedText = string.Empty;

                if (_dialogueLabel != null)
                {
                    _dialogueLabel.text = _displayedText;
                }
            }

            SetPanelVisible(false);
        }

        /// <summary>
        /// Re-queries the UIDocument after its visual tree has been created or rebuilt.
        /// This can be called safely by scene setup code after changing VisualTreeAsset.
        /// </summary>
        public bool RefreshUIReferences()
        {
            _dialoguePanel = null;
            _dialogueLabel = null;

            if (uidDocument == null)
            {
                LogMissingReferenceOnce(
                    ref _reportedMissingDocument,
                    $"{nameof(TypewriterDialogue)} on '{name}' requires a {nameof(UIDocument)} reference.");
                return false;
            }

            VisualElement root = uidDocument.rootVisualElement;
            if (root == null)
            {
                LogMissingReferenceOnce(
                    ref _reportedMissingRoot,
                    $"{nameof(TypewriterDialogue)} on '{name}' could not access the UIDocument rootVisualElement.");
                return false;
            }

            _reportedMissingDocument = false;
            _reportedMissingRoot = false;

            _dialoguePanel = root.Q<VisualElement>(dialoguePanelElementName);
            if (_dialoguePanel == null)
            {
                LogMissingReferenceOnce(
                    ref _reportedMissingPanel,
                    $"{nameof(TypewriterDialogue)} on '{name}' could not find a VisualElement named " +
                    $"'{dialoguePanelElementName}' in the UIDocument.");
                return false;
            }

            _reportedMissingPanel = false;

            _dialogueLabel = _dialoguePanel.Q<Label>(dialogueLabelElementName);
            if (_dialogueLabel == null)
            {
                LogMissingReferenceOnce(
                    ref _reportedMissingLabel,
                    $"{nameof(TypewriterDialogue)} on '{name}' could not find a Label named " +
                    $"'{dialogueLabelElementName}' inside '{dialoguePanelElementName}'.");
                return false;
            }

            _reportedMissingLabel = false;
            _dialogueLabel.text = _displayedText;
            SetPanelVisible(_isPresenting);
            return true;
        }

        private IEnumerator PresentationRoutine(
            string text,
            float charactersPerSecond,
            int charactersPerBlip,
            float completedTextHoldDuration)
        {
            int blipCharacterCounter = 0;
            float delayPerCharacter = 1f / charactersPerSecond;
            WaitForSeconds characterDelay = new WaitForSeconds(delayPerCharacter);

            for (int characterIndex = 0; characterIndex < text.Length; characterIndex++)
            {
                _displayedText = text.Substring(0, characterIndex + 1);
                _dialogueLabel.text = _displayedText;

                char character = text[characterIndex];
                if (!char.IsWhiteSpace(character) && !char.IsPunctuation(character))
                {
                    blipCharacterCounter++;
                    if (blipCharacterCounter >= charactersPerBlip)
                    {
                        PlayVocalBlip();
                        blipCharacterCounter = 0;
                    }
                }

                yield return characterDelay;
            }

            _displayedText = text;
            _dialogueLabel.text = _displayedText;

            if (completedTextHoldDuration > 0f)
            {
                yield return new WaitForSeconds(completedTextHoldDuration);
            }

            FinishPresentation();
        }

        private void PlayVocalBlip()
        {
            if (voiceSource == null || vocalBlips == null || vocalBlips.Length == 0)
            {
                return;
            }

            int clipIndex = ChooseBlipIndex();
            AudioClip clip = vocalBlips[clipIndex];
            _lastBlipIndex = clipIndex;

            if (clip == null)
            {
                return;
            }

            float lowPitch = Mathf.Min(minimumPitch, maximumPitch);
            float highPitch = Mathf.Max(minimumPitch, maximumPitch);

            // Play(), rather than PlayOneShot(), lets a new short syllable replace
            // one that is still playing while retaining a single voice AudioSource.
            voiceSource.Stop();
            voiceSource.pitch = UnityEngine.Random.Range(lowPitch, highPitch);
            voiceSource.clip = clip;
            voiceSource.Play();
        }

        private int ChooseBlipIndex()
        {
            if (vocalBlips.Length == 1)
            {
                return 0;
            }

            int index = UnityEngine.Random.Range(0, vocalBlips.Length);
            if (index == _lastBlipIndex)
            {
                index = (index + UnityEngine.Random.Range(1, vocalBlips.Length)) % vocalBlips.Length;
            }

            return index;
        }

        private void FinishPresentation()
        {
            _presentationCoroutine = null;

            if (voiceSource != null)
            {
                voiceSource.Stop();
                voiceSource.pitch = _pitchBeforePresentation;
            }

            _isPresenting = false;
            SetPanelVisible(false);
            DialogueCompleted?.Invoke();
        }

        private bool EnsureUIReferences()
        {
            bool referencesAreCurrent =
                _dialoguePanel != null &&
                _dialoguePanel.parent != null &&
                _dialogueLabel != null &&
                _dialogueLabel.parent != null;

            return referencesAreCurrent || RefreshUIReferences();
        }

        private void SetPanelVisible(bool visible)
        {
            if (_dialoguePanel != null)
            {
                _dialoguePanel.style.display = visible
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            }
        }

        private void LogMissingReferenceOnce(ref bool alreadyReported, string message)
        {
            if (alreadyReported)
            {
                return;
            }

            alreadyReported = true;
            Debug.LogError(message, this);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            minimumPitch = Mathf.Max(0.01f, minimumPitch);
            maximumPitch = Mathf.Max(0.01f, maximumPitch);

            if (string.IsNullOrWhiteSpace(dialoguePanelElementName))
            {
                dialoguePanelElementName = "JudgeDialoguePanel";
            }

            if (string.IsNullOrWhiteSpace(dialogueLabelElementName))
            {
                dialogueLabelElementName = "DialogueLabel";
            }
        }
#endif
    }
}
