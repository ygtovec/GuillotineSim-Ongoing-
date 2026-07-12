using UnityEngine;

namespace GuillotineSim.Scripts.Character
{
    /// <summary>
    /// Future controller for individual pear figure presentation and reactions.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FigureController : MonoBehaviour
    {
        // TODO: Drive character animation and presentation state from authoritative trial events.
        // TODO: Avoid owning gameplay rules, voting decisions, or outcome selection.
        // TODO: Reference character identity through IDs defined by JSON-backed data.
        [SerializeField] private CharacterController controller;
        
        [Header("Movement fields")]
        [SerializeField] private Transform targetPosition;
        [SerializeField] private float moveSpeed = 1f;

        private void Awake()
        {
            controller ??= GetComponent<CharacterController>();
        }

        private void FixedUpdate()
        {
            // 1. Calculate direction and target rotation
            Vector3 facingDirection = targetPosition.position - transform.position;
            Quaternion targetRotation = Quaternion.LookRotation(facingDirection);
            
            // 2. Smoothly rotate over time (turnSpeed determines how fast it rotates)
            //transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            
            
            var direction = new Vector3(targetPosition.position.x - transform.position.x, 0, targetPosition.position.z - transform.position.z).normalized;
            controller.Move(Time.fixedDeltaTime * moveSpeed * direction);
        }
    }
}
