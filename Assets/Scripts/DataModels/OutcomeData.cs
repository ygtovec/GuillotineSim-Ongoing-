using UnityEngine;

namespace GuillotineSim.Scripts.DataModels
{
    /// <summary>
    /// Future data model for JSON-defined outcome content.
    /// </summary>
    [CreateAssetMenu(fileName = "NewOutcome", menuName = "Guillotine/Outcome Data")]
    public class OutcomeData : ScriptableObject
    {
        // TODO: Represent an outcome identified by a stable ID.
        // TODO: Hold data loaded from JSON files under Data/Outcomes.
        // TODO: Keep this model separate from player input and UI presentation.
        public string outcomeId;
        public string outcomeDescription;
    }
}
