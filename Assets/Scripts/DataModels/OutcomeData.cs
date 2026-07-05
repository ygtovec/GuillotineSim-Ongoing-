namespace GuillotineSim.Scripts.DataModels
{
    /// <summary>
    /// Future data model for JSON-defined outcome content.
    /// </summary>
    public class OutcomeData
    {
        // TODO: Represent an outcome identified by a stable ID.
        // TODO: Hold data loaded from JSON files under Data/Outcomes.
        // TODO: Keep this model separate from player input and UI presentation.
        public string OutcomeId { get; set; }
        public string OutcomeDescription { get; set; }
    }
}
