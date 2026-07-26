using System;
using UnityEngine;

namespace GuillotineSim.Scripts.UI
{
    /// <summary>
    /// Inspector data for one kind of Judge presentation.
    /// The spoken text is supplied at runtime by the trial system.
    /// </summary>
    [Serializable]
    public sealed class JudgePresentationSettings
    {
        [SerializeField] private string animatorTrigger;
        [SerializeField] private AudioClip oneShotSound;

        [Header("Dialogue Timing")]
        [SerializeField, Min(0.01f)] private float charactersPerSecond = 30f;
        [SerializeField, Min(1)] private int charactersPerBlip = 3;
        [SerializeField, Min(0f)] private float completedTextHoldDuration = 1.5f;

        public string AnimatorTrigger => animatorTrigger;
        public AudioClip OneShotSound => oneShotSound;
        public float CharactersPerSecond => Mathf.Max(0.01f, charactersPerSecond);
        public int CharactersPerBlip => Mathf.Max(1, charactersPerBlip);
        public float CompletedTextHoldDuration => Mathf.Max(0f, completedTextHoldDuration);

        public JudgePresentationSettings()
        {
        }

        public JudgePresentationSettings(string animatorTrigger)
        {
            this.animatorTrigger = animatorTrigger;
        }
    }
}
