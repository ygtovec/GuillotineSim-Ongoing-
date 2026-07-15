using GuillotineSim.Scripts.DataModels;
using UnityEngine;

namespace GuillotineSim.Scripts.Systems
{
    /// <summary>
    /// Future composer for building trial scenarios from data-driven content.
    /// </summary>
    public class TrialComposer : MonoBehaviour
    {
        // TODO: Assemble trial definitions from JSON-backed character, accusation, and outcome IDs.
        // TODO: Provide prepared trial content to TrialEventManager without deciding final outcomes.
        // TODO: Keep composition deterministic enough for a future authoritative host model.
        [SerializeField] private TrialDataPool trialDataPool;

        public TrialContext ComposeTrialContext() //Will select figure, accusation and defense
        {
            var context = new TrialContext(
                characterData: trialDataPool.characterData[ReturnRandomIndex(trialDataPool.characterData.Length)]
            );
            return context;
        }

        private int ReturnRandomIndex(int count)
        {
            return Random.Range(0, count);
        }
    }
}
