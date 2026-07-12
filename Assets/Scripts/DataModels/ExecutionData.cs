namespace GuillotineSim.Scripts.DataModels
{
    /// <summary>
    /// Future data model for JSON-defined execution content.
    /// </summary>
    public class ExecutionData
    {
        // TODO: Represent an outcome identified by a stable ID.
        // TODO: Hold data loaded from JSON files under Data/Outcomes.
        // TODO: Keep this model separate from player input and UI presentation.
        public string ExecutionId { get; set; }
        public string ExecutionDescription { get; set; }
    }
}