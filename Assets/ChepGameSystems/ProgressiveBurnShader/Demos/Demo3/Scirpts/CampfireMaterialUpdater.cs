namespace ChepGameSystems.ProgressiveBurnShader
{
    using UnityEngine;
    using System.Collections.Generic;
    using System.Linq;
    
    /// <summary>
    /// A component that updates the campfire's material parameters.
    /// </summary>
    public sealed class CampfireMaterialUpdater : MonoBehaviour
    {
        private static readonly int BURN_AMOUNT_PARAMETER_NAME = Shader.PropertyToID("_BurnAmount");
        private static readonly int USE_WORLD_SPACE_PARAMETER_NAME = Shader.PropertyToID("_UseWorldSpace");

        private static Dictionary<int, string> BurnDirectionValues = new Dictionary<int, string>()
        {
            { 0, "_BURNDIRECTION_TOPTOBOTTOM" },
            { 1, "_BURNDIRECTION_BOTTOMTOTOP" },
            { 2, "_BURNDIRECTION_RIGHTTOLEFT" },
            { 3, "_BURNDIRECTION_LEFTTORIGHT" },
            { 4, "_BURNDIRECTION_FRONTTOBACK" },
            { 5, "_BURNDIRECTION_BACKTOFRONT" },
        };
        
        private const int DEFAULT_BURN_DIRECTION = 0;
        
        public int BurnDirection => _logsMeshRenderers.Count > 0 ? 
            BurnDirectionValues.FirstOrDefault(pair => _logsMeshRenderers[0].material.IsKeywordEnabled(pair.Value)).Key : 
            DEFAULT_BURN_DIRECTION;
        
        public bool UseWorldSpace => _logsMeshRenderers.Any(log =>
            Mathf.Approximately(log.material.GetFloat(USE_WORLD_SPACE_PARAMETER_NAME), 1f));
        
        [SerializeField] private List<MeshRenderer> _logsMeshRenderers = new List<MeshRenderer>();
        
        private CampfireController _campfireController = default;

        private void Awake() => _campfireController = FindFirstObjectByType<CampfireController>();

        private void OnEnable()
        {
            if (_campfireController != null)
            {
                _campfireController.onBurningValueChanged += ChangeLogsBurnAmount;
            }
        }

        private void OnDisable()
        {
            if (_campfireController != null)
            {
                _campfireController.onBurningValueChanged -= ChangeLogsBurnAmount;
            }
        }
        
        public void ChangeLogsBurnDirection(int direction)
        {
            foreach (MeshRenderer logMeshRenderer in _logsMeshRenderers)
            {
                foreach (KeyValuePair<int, string> pair in BurnDirectionValues)
                {
                    if (pair.Key == direction)
                    {
                        logMeshRenderer.material.EnableKeyword(pair.Value);
                    }
                    else
                    {
                        logMeshRenderer.material.DisableKeyword(pair.Value);
                    }
                }
            }
        }
        
        public void ChangeLogsWorldSpace(bool state)
        {
            foreach (MeshRenderer logMeshRenderer in _logsMeshRenderers)
            {
                logMeshRenderer.material.SetFloat(USE_WORLD_SPACE_PARAMETER_NAME, state ? 1f : 0f);
            }
        }
        
        private void ChangeLogsBurnAmount(float value)
        {
            foreach (MeshRenderer logMeshRenderer in _logsMeshRenderers)
            {
                logMeshRenderer.material.SetFloat(BURN_AMOUNT_PARAMETER_NAME, value);
            }
        }
    }
}