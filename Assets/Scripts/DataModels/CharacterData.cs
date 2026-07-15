using UnityEngine;

namespace GuillotineSim.Scripts.DataModels
{
    /// <summary>
    /// Future data model for JSON-defined character content.
    /// </summary>
    [CreateAssetMenu(fileName = "NewCharacter", menuName = "Guillotine/Character Data")]
    public class CharacterData : ScriptableObject
    {
        // TODO: Represent a character identified by a stable ID.
        // TODO: Hold data loaded from JSON files under Data/Characters.
        // TODO: Keep this model free of gameplay flow and scene-spawning logic.
        public string characterId;
        [TextArea] public string characterDescription;
        public GameObject characterPrefab;
    }
}
