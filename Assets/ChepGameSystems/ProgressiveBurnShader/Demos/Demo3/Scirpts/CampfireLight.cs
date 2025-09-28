namespace ChepGameSystems.ProgressiveBurnShader
{
    using UnityEngine;

    /// <summary>
    /// Light emitted by the campfire with intensity dependent on the burning state.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public sealed class CampfireLight : MonoBehaviour
    {
        [SerializeField] private AnimationCurve intensityCurve = default;
        
        private Light _light = default;
        
        private CampfireController _campfireController = default;

        private void Awake()
        {
            _light = GetComponent<Light>();
            _campfireController = FindFirstObjectByType<CampfireController>();
        }

        private void OnEnable()
        {
            if (_campfireController != null)
            {
                _campfireController.onBurningValueChanged += ChangeIntensity;
            }
        }

        private void OnDisable()
        {
            if (_campfireController != null)
            {
                _campfireController.onBurningValueChanged -= ChangeIntensity;
            }
        }

        private void ChangeIntensity(float value) => _light.intensity = intensityCurve.Evaluate(value);
    }
}