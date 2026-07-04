using GuillotineSim.Scripts.DataModels;
using UnityEngine;

namespace GuillotineSim.Scripts.Systems
{
    public class CharacterSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject[] characterPrefab;
        [SerializeField] private Transform spawnPoint;

        public void SpawnCharacter(TrialContext context)
        {
            if (characterPrefab != null && spawnPoint != null)
            {
                Instantiate(characterPrefab[Random.Range(0, characterPrefab.Length)], spawnPoint.position, spawnPoint.rotation);
            }
            else
            {
                Debug.LogWarning("Character prefab or spawn point is not assigned.");
            }
        }
    }
}