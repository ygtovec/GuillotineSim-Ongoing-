using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;
using System;
using GuillotineSim.Scripts.Systems;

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
        
        private TrialPoint _target;
        private Vector3 _targetPosition;
        private Quaternion _targetRotation;
        private bool _canMove = false;
        private bool _isRotating = true;
        //private bool _reachedDestination = false;
        
        public event Action OnReachedDestinationPoint;


        private void Awake()
        {
            controller ??= GetComponent<CharacterController>();
        }

        private void FixedUpdate()
        {
            ApplyGravity();
            
            if(_isRotating)
            {
                FlipFacingDirection();
                return;
            }
            
            if(!_canMove) return;
            
            FigureMovement();
        }

        private void OnReachedTarget()
        {
            if(_target.TrialPointType == TrialPointType.AccusationPoint)
            {
                Debug.Log("Reached Accusation Point");
            }
            else if(_target.TrialPointType == TrialPointType.ExecutionPoint)
            {
                Debug.Log("Reached Execution Point");
            }
            
            //_reachedDestination = true;
            _canMove  = false;
            _isRotating = true;
            _targetRotation = _target.Rotation;
        }

        private void FigureMovement()
        {
            var direction = new Vector3(_targetPosition.x - transform.position.x, 0, _targetPosition.z - transform.position.z).normalized;
            controller.Move(Time.fixedDeltaTime * moveSpeed * direction);
            
            if(Vector3.Distance(transform.position, _targetPosition) < 1f)
            {
                OnReachedTarget();
                OnReachedDestinationPoint?.Invoke();
            }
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
            controller.Move(new Vector3(0, _gravity, 0) * Time.fixedDeltaTime);
        }

        private void FlipFacingDirection()
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, _targetRotation, rotationSpeed * Time.fixedDeltaTime);

            if (Quaternion.Angle(transform.rotation, _targetRotation) < 0.1f)
            {
                transform.rotation = _targetRotation;
                _isRotating = false;
            }
        }

        public void SetDestinationPoint(TrialPoint trialPoint)
        {
            if (!trialPoint)
            {
                Debug.LogError("Character target position is null.");
                return;
            }
            
            _target = trialPoint;
            _targetPosition = trialPoint.StandingPoint; //Set destination point
            //_reachedDestination = false;
            _isRotating = false;

            Vector3 facingDirection = new Vector3(_targetPosition.x - transform.position.x, 0, _targetPosition.z - transform.position.z);

            if (facingDirection.sqrMagnitude >= 0.001f)
            {
                _targetRotation = Quaternion.LookRotation(facingDirection);
                _isRotating = true;
            }
            
            Debug.Log("Target set");
            _canMove = true;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, _targetPosition);
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(_targetPosition, 0.5f);
        }
    }
}
