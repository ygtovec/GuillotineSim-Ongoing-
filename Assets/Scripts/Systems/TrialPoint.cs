using System;
using UnityEngine;

namespace GuillotineSim.Scripts.Systems
{
    public enum TrialPointType
    {
        AccusationPoint,
        ExecutionPoint
    }
    
    public class TrialPoint : MonoBehaviour
    {
        [SerializeField] private TrialPointType trialPointType;
        [SerializeField] private Transform standingAnchor;
        
        public TrialPointType TrialPointType => trialPointType;
        public Vector3 StandingPoint => standingAnchor.position;
        public Quaternion Rotation => standingAnchor.rotation;
    }
}