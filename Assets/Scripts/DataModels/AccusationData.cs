namespace GuillotineSim.Scripts.DataModels
{
    /// <summary>
    /// Future data model for JSON-defined accusation content.
    /// </summary>
    public class AccusationData
    {
        // TODO: Represent an accusation identified by a stable ID.
        // TODO: Hold data loaded from JSON files under Data/Accusations.
        // TODO: Keep this model free of outcome resolution logic.
        public string AccusationId { get; set; }
        public string AccusationName { get; set; }
        public string AccusationDescription { get; set; }
    }
}
