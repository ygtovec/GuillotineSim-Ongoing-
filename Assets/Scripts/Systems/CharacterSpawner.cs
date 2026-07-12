using UnityEngine;
using System;

namespace GuillotineSim.Scripts.Systems
{
    //This class handles spawning figures to accuse.
    //It also provides an event to notify when a character has been spawned.
    public class CharacterSpawner : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        
        public event Action OnCharacterSpawned;

        public void SpawnCharacter(GameObject characterPrefab)
        {
            Instantiate(characterPrefab, spawnPoint.position, spawnPoint.rotation);
            OnCharacterSpawned?.Invoke();
            
            //Instantiate(_prefabRegistry[context.CharacterData.CharacterId], spawnPoint.position, spawnPoint.rotation);
        }
    }
}