namespace ChepGameSystems.ProgressiveBurnShader
{
    using UnityEngine;

    /// <summary>
    /// Campfire parameters view controller.
    /// </summary>
    public class CampfireViewController : MonoBehaviour
    {
        [SerializeField] private CampfireView _view = default;

        [SerializeField] private CampfireController _campfireController = default;
        
        [SerializeField] private CampfireMaterialUpdater _materialUpdater = default;
        
        private void OnEnable()
        {
            _view.onBurnDirectionChanged += ChangeBurnDirection;
            _view.onBurningSpeedChanged += ChangeBurningSpeed;
            _view.onUseWorldSpaceChanged += ChangeWorldSpaceParameter;
            
            UpdateView();
        }

        private void OnDisable()
        {
            _view.onBurnDirectionChanged -= ChangeBurnDirection;
            _view.onBurningSpeedChanged -= ChangeBurningSpeed;
            _view.onUseWorldSpaceChanged -= ChangeWorldSpaceParameter;
        }

        private void UpdateView()
        {
            _view.UpdateBurnDirectionView(_materialUpdater.BurnDirection);
            _view.UpdateBurningSpeedView(_campfireController.BurningSpeed);
            _view.UpdateUseWorldSpaceView(_materialUpdater.UseWorldSpace);
        }
        
        private void ChangeBurnDirection(int directionValue) => _materialUpdater.ChangeLogsBurnDirection(directionValue);
        
        private void ChangeBurningSpeed(float speed) => _campfireController.BurningSpeed = speed;

        private void ChangeWorldSpaceParameter(bool state) => _materialUpdater.ChangeLogsWorldSpace(state);
    }
}