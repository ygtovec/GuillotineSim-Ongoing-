using GuillotineSim.Scripts.Utilities;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;
using System;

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
        [SerializeField] private CharacterController controller;
        
        [Header("Movement settings")]
        [SerializeField] private float moveSpeed = 1f;
        [SerializeField] private float rotationSpeed = 1f;
        private float _gravity = -9.81f;

        private Vector3 _targetPosition;
        private Transform _accusationPoint, _executionPoint;
        [SerializeField] private LayerMask destinationPointsMask;
        
        public event Action OnReachedDestinationPoint;


        private void Awake()
        {
            controller ??= GetComponent<CharacterController>();
        }
        
        private void FixedUpdate()
        {
            if(_targetPosition == Vector3.zero) return;
            
            FlipFacingDirection();
            FigureMovement();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!destinationPointsMask.ContainsLayer(other.gameObject.layer)) return;
            Debug.Log("FigureController entered destination point: " +  other.gameObject.name);
            _targetPosition = Vector3.zero;
            var targetRotation = transform.rotation * Quaternion.Euler(0, 90, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            OnReachedDestinationPoint?.Invoke();
        }

        private void FigureMovement()
        {
            ApplyGravity();
            
            var direction = new Vector3(_targetPosition.x - transform.position.x, _gravity, _targetPosition.z - transform.position.z).normalized;
            controller.Move(Time.fixedDeltaTime * moveSpeed * direction);
        }

        private void ApplyGravity()
        {
            if (controller.isGrounded)
            {
                _gravity = -2f;
            }
            else
            {
                _gravity -= 9.81f * Time.deltaTime;
            }
        }

        private void FlipFacingDirection()
        {
            // 1. Calculate direction and target rotation
            Vector3 facingDirection = _targetPosition - transform.position;
            Quaternion targetRotation = Quaternion.LookRotation(facingDirection);
            
            // 2. Smoothly rotate over time (rotationSpeed determines how fast it rotates)
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        public void SetDestinationPoint(Transform accusationPoint,  Transform executionPoint)
        {
            _accusationPoint = accusationPoint;
            _executionPoint = executionPoint;

            if (!_accusationPoint || !_executionPoint)
            {
                Debug.LogError("Character target position is null.");
                return;
            }
            
            _targetPosition =  _accusationPoint.position;
            Debug.Log("Target set");
        }
    }
}
