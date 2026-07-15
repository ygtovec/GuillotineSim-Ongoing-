using UnityEngine;

namespace GuillotineSim.Scripts.DataModels
{
    /// <summary>
    /// Future data model for JSON-defined execution content.
    /// </summary>
    [CreateAssetMenu(fileName = "NewExecution", menuName = "Guillotine/Execution Data")]
    public class ExecutionData : ScriptableObject
    {
        // TODO: Represent an outcome identified by a stable ID.
        // TODO: Hold data loaded from JSON files under Data/Outcomes.
        // TODO: Keep this model separate from player input and UI presentation.
        public string executionId;
        public string executionDescription;
    }
}