namespace ChepGameSystems.ProgressiveBurnShader
{
    using UnityEngine;
    using System.Linq;

    /// <summary>
    /// Object Material Parameter Setter.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
    public class ProgressiveBurnParameterSetter : MonoBehaviour
    {
        private static readonly int Props_ObjectBoundsCenter = Shader.PropertyToID("_ObjectBoundsCenter");
        private static readonly int Props_ObjectBoundsSize = Shader.PropertyToID("_ObjectBoundsSize");

        [SerializeField, Tooltip("May be useful when dynamically creating an object")] private bool _isInitializedOnAwake = true;

        private Renderer _objectRenderer = default;
        private MaterialPropertyBlock _propertyBlock = default;

        private void Awake()
        {
            if (_isInitializedOnAwake)
            {
                InitializeParameters();
            }
        }

        public virtual void InitializeParameters()
        {
            _objectRenderer = GetComponent<MeshRenderer>();

            if (_objectRenderer == null)
            {
                Debug.LogWarning("Could not find a Renderer to get material.", this);
                return;
            }
            
            //NOTE: Checking for the required material.
            int materialIndex = _objectRenderer.sharedMaterials.ToList().FindIndex(
                material => 
                    material != null && 
                    (material.HasProperty(Props_ObjectBoundsCenter) || material.HasProperty(Props_ObjectBoundsSize)));
            
            if(materialIndex < 0)
            {
                Debug.LogWarning($"Material \"ProgressiveBurn\" is not defined.", this);
                return;
            }
            
            
            MeshFilter meshFilter = GetComponent<MeshFilter>();
            
            if (meshFilter != null && meshFilter.sharedMesh != null)
            {
                Vector3 localBoundsCenter = meshFilter.sharedMesh.bounds.center;
                Vector3 localBoundsSize = meshFilter.sharedMesh.bounds.size;
                
                _propertyBlock = new MaterialPropertyBlock();
                _propertyBlock.SetVector(Props_ObjectBoundsCenter, localBoundsCenter);
                _propertyBlock.SetVector(Props_ObjectBoundsSize, localBoundsSize);
                
                _objectRenderer.SetPropertyBlock(_propertyBlock, materialIndex);
            }
            else
            {
                Debug.LogWarning("Could not find a MeshFilter to get parameters for the material.", this);
            }
        }
    }
}