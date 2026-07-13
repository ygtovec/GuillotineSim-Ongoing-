using System;
using UnityEngine;

namespace GuillotineSim.Scripts.DataModels
{ 
    //A serializable class that will provide data to the CharacterSpawner for mapping character IDs to their corresponding prefabs.
    //This allows for easy configuration in the Unity Inspector.
    [Serializable] public class CharacterPrefabRegistry //A temporary base logic and data class which will be replaced with ScriptableObject class type
    {
        public string characterID;
        public string characterDescription;
        public GameObject characterPrefab;
    }
}