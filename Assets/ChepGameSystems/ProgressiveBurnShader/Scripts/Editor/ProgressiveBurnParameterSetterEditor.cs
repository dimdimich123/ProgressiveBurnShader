namespace ChepGameSystems.ProgressiveBurnShader
{
    using UnityEngine;
    using UnityEditor;

    /// <summary>
    /// Custom Editor for parameter setter.
    /// </summary>
    /// <remarks>
    /// Draws an "Initialize" button under default GUI. 
    /// </remarks>
    [CustomEditor(typeof(ProgressiveBurnParameterSetter))]
    public class ProgressiveBurnParameterSetterEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (GUILayout.Button("Initialize"))
            {
                ((ProgressiveBurnParameterSetter)target).InitializeParameters();
            }
        }
    }
}