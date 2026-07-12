using GuillotineSim.Scripts.DataModels;
using GuillotineSim.Scripts.Utilities;
using UnityEngine;

namespace GuillotineSim.Scripts.Systems
{
    /// <summary>
    /// Future composer for building trial scenarios from data-driven content.
    /// </summary>
    public class TrialComposer : MonoBehaviour
    {
        // TODO: Assemble trial definitions from JSON-backed character, accusation, and outcome IDs.
        // TODO: Provide prepared trial content to TrialEventManager without deciding final outcomes.
        // TODO: Keep composition deterministic enough for a future authoritative host model.
        
        [SerializeField] private JsonLoader jsonLoader;

        public void ComposeTrialContext()
        {
            var context = new TrialContext();
            //Waiting for the JsonLoader to load the character prefabs and populate the PrefabRegistry dictionary, further development needed
        }
    }
}
