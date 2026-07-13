using UnityEngine;

namespace GuillotineSim.Scripts.DataModels
{
    /// <summary>
    /// Future data model for JSON-defined character content.
    /// </summary>
    public class CharacterData
    {
        // TODO: Represent a character identified by a stable ID.
        // TODO: Hold data loaded from JSON files under Data/Characters.
        // TODO: Keep this model free of gameplay flow and scene-spawning logic.
        public string CharacterId { get; set; }
        public string CharacterDescription { get; set; }
        public GameObject CharacterPrefab { get; set; }
    }
}
