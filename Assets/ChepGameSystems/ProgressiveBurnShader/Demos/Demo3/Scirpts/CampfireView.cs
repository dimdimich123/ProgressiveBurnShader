namespace ChepGameSystems.ProgressiveBurnShader
{
    using UnityEngine;
    using UnityEngine.UI;
    using System;
    
    /// <summary>
    /// Campfire parameters view.
    /// </summary>
    public sealed class CampfireView : MonoBehaviour
    {
        private const string BURNING_SPEED_FORMAT = "0.00";
        
        public event Action<int> onBurnDirectionChanged = delegate { };

        public event Action<bool> onUseWorldSpaceChanged = delegate { };
        
        public event Action<float> onBurningSpeedChanged = delegate { };
        
        [SerializeField] private Dropdown _burnDirectionDropdown = default;
        
        [SerializeField] private Toggle _useWorldSpaceToggle = default;
        
        [SerializeField] private Slider _burningSpeedSlider = default;
        [SerializeField] private Text _burningSpeedText = default;

        private void OnEnable()
        {
            _burnDirectionDropdown.onValueChanged.AddListener(NotifyOnBurnDirectionChanged);
            
            _useWorldSpaceToggle.onValueChanged.AddListener(NotifyOnUseWorldSpaceChanged);
            
            _burningSpeedSlider.onValueChanged.AddListener(UpdateBurningSpeedText);
            _burningSpeedSlider.onValueChanged.AddListener(NotifyOnBurningSpeedChanged);
        }

        private void OnDisable()
        {
            _burnDirectionDropdown.onValueChanged.RemoveListener(NotifyOnBurnDirectionChanged);
            
            _useWorldSpaceToggle.onValueChanged.RemoveListener(NotifyOnUseWorldSpaceChanged);
            
            _burningSpeedSlider.onValueChanged.RemoveListener(UpdateBurningSpeedText);
            _burningSpeedSlider.onValueChanged.RemoveListener(NotifyOnBurningSpeedChanged);
        }

        public void UpdateBurnDirectionView(int value) => _burnDirectionDropdown.SetValueWithoutNotify(value);
        
        public void UpdateUseWorldSpaceView(bool value) => _useWorldSpaceToggle.SetIsOnWithoutNotify(value);

        public void UpdateBurningSpeedView(float value)
        {
            _burningSpeedSlider.SetValueWithoutNotify(value);
            UpdateBurningSpeedText(value);
        }

        private void UpdateBurningSpeedText(float value) => _burningSpeedText.text = value.ToString(BURNING_SPEED_FORMAT);
        
        private void NotifyOnUseWorldSpaceChanged(bool value) => onUseWorldSpaceChanged(value);
        
        private void NotifyOnBurningSpeedChanged(float value) => onBurningSpeedChanged(value);
        
        private void NotifyOnBurnDirectionChanged(int value) => onBurnDirectionChanged(value);
    }
}