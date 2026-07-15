namespace GuillotineSim.Scripts.DataModels
{
    public class TrialContext
    {
        public CharacterData characterData;
        public AccusationData accusationData;
        public ExecutionData executionData;
        public OutcomeData outcomeData;
        public TrialContext(CharacterData characterData)
        {
            this.characterData = characterData;
            /*this.accusationData = accusationData;
            this.executionData = executionData;
            this.outcomeData = outcomeData;*/
        }
    }
}