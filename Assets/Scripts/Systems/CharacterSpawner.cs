using UnityEngine;
using System;
using GuillotineSim.Scripts.Character;

namespace GuillotineSim.Scripts.Systems
{
    //This class handles spawning figures to accuse.
    //It also provides an event to notify when a character has been spawned.
    public class CharacterSpawner : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Transform accusationPoint, executionPoint;
        
        public event Action OnCharacterSpawned;

        public void SpawnCharacter(GameObject characterPrefab)
        {
            var characterInstance = Instantiate(characterPrefab, spawnPoint.position, Quaternion.identity);
            if(characterInstance == null)
            {
                Debug.LogError("Character Prefab Not Found");
                return;
            }
            
            if (characterInstance.TryGetComponent(out FigureController figureController))
            {
                figureController.SetDestinationPoint(accusationPoint, executionPoint);
            }
            else
            {
                Debug.LogError("Character Prefab Not Found");
            }
            
            OnCharacterSpawned?.Invoke();
        }
    }
}