namespace ChepGameSystems.ProgressiveBurnShader
{
    using UnityEngine;
    using System;

    /// <summary>
    /// Campfire control component.
    /// </summary>
    public sealed class CampfireController : MonoBehaviour
    {
        private const float MIN_BURNING_SPEED = 0f;
        private const float MAX_BURNING_SPEED = 5f;
        
        public event Action<float> onBurningValueChanged = delegate { };

        public float BurningSpeed
        {
           get => _burningSpeed;

           set
           {
               if (!Mathf.Approximately(_burningSpeed, value) && value >= MIN_BURNING_SPEED && value <= MAX_BURNING_SPEED )
               {
                   _burningSpeed = value;
               }
           }
        }

        [SerializeField, Range(MIN_BURNING_SPEED, MAX_BURNING_SPEED)] private float _burningSpeed = 1f;

        private float _burningValue = 0f;

        private void Update()
        {
           _burningValue = ((float)Math.Cos(_burningSpeed * Time.time + 1) + 1) * 0.5f;
           
           // NOTE: Fixed the display of boundary values in the demo scene,
           // as the formula with Math.Cos doesn't output the boundary values of 1f and 0f.
           if (_burningValue > 0.999f)
           {
               _burningValue = 1f;
           }

           if (_burningValue < 0.001f)
           {
               _burningValue = 0f;
           }
           
           onBurningValueChanged(_burningValue);
        }
    }
}