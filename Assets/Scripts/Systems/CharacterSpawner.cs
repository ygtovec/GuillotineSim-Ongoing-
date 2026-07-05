using System.Collections.Generic;
using GuillotineSim.Scripts.DataModels;
using UnityEngine;
using System;

namespace GuillotineSim.Scripts.Systems
{
    //This class handles spawning figures to accuse.
    //Holds a serialized list of character prefabs and a dictionary for quick lookup by character ID.
    //It also provides an event to notify when a character has been spawned.
    public class CharacterSpawner : MonoBehaviour
    {
        [SerializeField] private List<CharacterPrefabRegistry> characterPrefabRegistry; //Serialized list of character prefabs to spawn, each with a unique character ID.
        
        //Dictionary reference which will hold a mapping of character IDs to their corresponding prefabs for quick lookup.
        //It is initialized in the Awake method by iterating through the serialized list and populating the dictionary.
        private Dictionary<string, GameObject> _prefabRegistry;
        
        [SerializeField] private Transform spawnPoint;
        
        public event Action<TrialState> OnCharacterSpawned;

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
            }
        }

        public void SpawnCharacter(TrialContext context)
        {
            if(!_prefabRegistry.TryGetValue(context.CharacterData.CharacterId, out var prefab))
            {
                Debug.LogError($"Character ID {context.CharacterData.CharacterId} not found in prefab registry.");
            }
            else
            {
                Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
                OnCharacterSpawned?.Invoke(TrialState.DefendantEntrance);
            }
            
            //Instantiate(_prefabRegistry[context.CharacterData.CharacterId], spawnPoint.position, spawnPoint.rotation);
        }
    }
}