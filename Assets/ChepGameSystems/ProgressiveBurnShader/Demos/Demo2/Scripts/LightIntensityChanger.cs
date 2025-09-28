namespace ChepGameSystems.ProgressiveBurnShader
{
    using UnityEngine;

    /// <summary>
    /// Component that changes light intensity over time.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public sealed class LightIntensityChanger : MonoBehaviour
    {
        [SerializeField] private AnimationCurve intensityCurve = default;
        
        [SerializeField] private float _intensityChangeSpeed = 0.1f;
        
        private float _curveValue = 0;
        
        private Light _light = default;

        private void Awake() => _light = GetComponent<Light>();

        private void Update()
        {
            _curveValue += _intensityChangeSpeed * Time.deltaTime;
            
            if (_curveValue > 1f)
            {
                _curveValue = 0f;
            }
            
            _light.intensity = intensityCurve.Evaluate(_curveValue);
        }
    }
}