namespace GuillotineSim.Scripts.Systems
{
    public enum TrialState
    {
        None,
        PreparingTrial,
        SpawningDefendant,
        DefendantEntrance,
        PresentingAccusation,
        Voting,
        DecisionPause,
        AnnouncingDecision,
        PlayingOutcome,
        CleaningUp,
        Cooldown
    }
}