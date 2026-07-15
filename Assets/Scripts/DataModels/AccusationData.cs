using UnityEngine;

namespace GuillotineSim.Scripts.DataModels
{
    /// <summary>
    /// Future data model for JSON-defined accusation content.
    /// </summary>
    [CreateAssetMenu(fileName = "NewAccusation", menuName = "Guillotine/Accusation Data")]
    public class AccusationData : ScriptableObject
    {
        // TODO: Represent an accusation identified by a stable ID.
        // TODO: Hold data loaded from JSON files under Data/Accusations.
        // TODO: Keep this model free of outcome resolution logic.
        public string accusationId;
        public string accusationDescription;
    }
}
