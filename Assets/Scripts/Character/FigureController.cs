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
        private Transform _destinationPoint;
        [SerializeField] private float moveSpeed = 1f;

        private void Awake()
        {
            controller ??= GetComponent<CharacterController>();

        }
        private void FixedUpdate()
        {
            if(!_destinationPoint) return;
            
            // 1. Calculate direction and target rotation
            Vector3 facingDirection = _destinationPoint.position - transform.position;
            Quaternion targetRotation = Quaternion.LookRotation(facingDirection);
            
            // 2. Smoothly rotate over time (turnSpeed determines how fast it rotates)
            //transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            
            
            var direction = new Vector3(_destinationPoint.position.x - transform.position.x, 0, _destinationPoint.position.z - transform.position.z).normalized;
            controller.Move(Time.fixedDeltaTime * moveSpeed * direction);
        }

        public void SetDestinationPoint(Transform target)
        {
            _destinationPoint = target;
            
            if (_destinationPoint == null)
            {
                Debug.LogError("Character target position is null.");
                return;
            }
            
            Debug.Log("Target set");
        }
    }
}
