using UnityEngine;

namespace GuillotineSim.Scripts.Utilities
{
    public static class Helpers
    {
        public static float RemapGap(float value, float originalMin, float originalMax, float newMin, float newMax, bool clamp)
        {
            float newValue = (value - originalMin) / (originalMax - originalMin) * (newMax - newMin) + newMin;
            if (clamp)
                newValue = Mathf.Clamp(newValue, newMin, newMax);
            return newValue;
        }
        
        public static bool ContainsLayer(this LayerMask mask, int layer)
        {
            return (mask.value & (1 << layer)) != 0;
        }
    }
}