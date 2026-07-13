using UnityEngine;
using System.Collections.Generic;
using GuillotineSim.Scripts.DataModels;

namespace GuillotineSim.Scripts.Utilities
{
    /// <summary>
    /// Future utility for loading gameplay content from JSON files.
    /// </summary>
    public class JsonLoader : MonoBehaviour
    {
        // TODO: Load characters, accusations, executions and outcomes from JSON content files.
        // TODO: Preserve ID-based lookup for all gameplay content.
        // TODO: Avoid owning trial state, networking, voting, or spawning responsibilities.
        
        [SerializeField] private List<CharacterPrefabRegistry> characterPrefabRegistry; //Serialized list of character prefabs to spawn, each with a unique character ID.
        //Dictionary reference which will hold a mapping of character IDs to their corresponding prefabs for quick lookup.
        //It is initialized in the Awake method by iterating through the serialized list and populating the dictionary.
        private Dictionary<string, GameObject> _prefabRegistry;
        public Dictionary<string, GameObject> PrefabRegistry => _prefabRegistry; //Public getter for the prefab registry dictionary, allowing other classes to access the mapping of character IDs to prefabs.

        private void Awake() //Handles dictionary iteration and population of the prefab registry from the serialized list of character prefabs.
        {
            _prefabRegistry = new Dictionary<string, GameObject>();
            foreach (var registry in characterPrefabRegistry)
            {
                if (_prefabRegistry.ContainsKey(registry.characterID)) //Duplication check to ensure that each character ID is unique in the registry.
                {
                    Debug.LogWarning($"Duplicate Character ID: {registry.characterID}");
                    continue;
                }
                _prefabRegistry.Add(registry.characterID, registry.characterPrefab);
                Debug.Log($"Character added with ID: {registry.characterID} and Prefab: {registry.characterPrefab.name}");
            }
        }
    }
}
