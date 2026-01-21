using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Controller for rigged face mesh with blend shapes and facial expressions
/// </summary>
[RequireComponent(typeof(SkinnedMeshRenderer))]
public class FaceMeshController : MonoBehaviour
{
    [Header("Face Mesh Reference")]
    [SerializeField] private SkinnedMeshRenderer faceMeshRenderer;
    
    [Header("Blend Shape Settings")]
    [SerializeField] private bool enableBlendShapes = true;
    [SerializeField] private float blendShapeSpeed = 5f;
    
    /// <summary>
    /// Get or set the blend shape interpolation speed
    /// </summary>
    public float BlendShapeSpeed
    {
        get { return blendShapeSpeed; }
        set { blendShapeSpeed = Mathf.Max(0.1f, value); }
    }
    
    [Header("Expression Presets")]
    [SerializeField] private FacialExpression[] expressions;
    
    private Dictionary<string, int> blendShapeIndexMap = new Dictionary<string, int>();
    private Dictionary<string, float> currentBlendShapeValues = new Dictionary<string, float>();
    private Mesh faceMesh;
    
    [System.Serializable]
    public class FacialExpression
    {
        public string name;
        public BlendShapeValue[] blendShapes;
        
        [System.Serializable]
        public class BlendShapeValue
        {
            public string blendShapeName;
            public float value;
        }
    }
    
    void Start()
    {
        // Get or find SkinnedMeshRenderer
        if (faceMeshRenderer == null)
        {
            faceMeshRenderer = GetComponent<SkinnedMeshRenderer>();
        }
        
        if (faceMeshRenderer == null)
        {
            Debug.LogWarning("FaceMeshController: No SkinnedMeshRenderer found. Face mesh will not work.");
            enabled = false;
            return;
        }
        
        // Get the mesh
        faceMesh = faceMeshRenderer.sharedMesh;
        if (faceMesh == null)
        {
            Debug.LogWarning("FaceMeshController: No mesh found on SkinnedMeshRenderer.");
            enabled = false;
            return;
        }
        
        // Build blend shape index map
        BuildBlendShapeMap();
        
        // Initialize default expressions if none provided
        if (expressions == null || expressions.Length == 0)
        {
            CreateDefaultExpressions();
        }
    }
    
    void Update()
    {
        if (!enableBlendShapes || faceMesh == null) return;
        
        // Smoothly interpolate blend shapes towards target values
        foreach (var kvp in currentBlendShapeValues)
        {
            if (blendShapeIndexMap.ContainsKey(kvp.Key))
            {
                int index = blendShapeIndexMap[kvp.Key];
                float currentValue = faceMeshRenderer.GetBlendShapeWeight(index);
                float targetValue = kvp.Value;
                
                if (Mathf.Abs(currentValue - targetValue) > 0.01f)
                {
                    float newValue = Mathf.Lerp(currentValue, targetValue, Time.deltaTime * blendShapeSpeed);
                    faceMeshRenderer.SetBlendShapeWeight(index, newValue);
                }
                else
                {
                    faceMeshRenderer.SetBlendShapeWeight(index, targetValue);
                }
            }
        }
    }
    
    /// <summary>
    /// Build a map of blend shape names to indices
    /// </summary>
    void BuildBlendShapeMap()
    {
        if (faceMesh == null) return;
        
        blendShapeIndexMap.Clear();
        
        int blendShapeCount = faceMesh.blendShapeCount;
        for (int i = 0; i < blendShapeCount; i++)
        {
            string blendShapeName = faceMesh.GetBlendShapeName(i);
            blendShapeIndexMap[blendShapeName] = i;
        }
        
        Debug.Log($"FaceMeshController: Found {blendShapeCount} blend shapes");
    }
    
    /// <summary>
    /// Set a blend shape value by name
    /// </summary>
    public void SetBlendShape(string blendShapeName, float value)
    {
        value = Mathf.Clamp01(value);
        
        // If no blend shapes exist, silently return
        if (blendShapeIndexMap == null || blendShapeIndexMap.Count == 0)
        {
            return;
        }
        
        if (blendShapeIndexMap.ContainsKey(blendShapeName))
        {
            currentBlendShapeValues[blendShapeName] = value * 100f; // Blend shapes use 0-100 range
        }
        else
        {
            // Only warn if we have blend shapes but this one wasn't found
            Debug.LogWarning($"Blend shape '{blendShapeName}' not found on face mesh.");
        }
    }
    
    /// <summary>
    /// Get current blend shape value
    /// </summary>
    public float GetBlendShape(string blendShapeName)
    {
        if (blendShapeIndexMap.ContainsKey(blendShapeName))
        {
            int index = blendShapeIndexMap[blendShapeName];
            return faceMeshRenderer.GetBlendShapeWeight(index) / 100f;
        }
        return 0f;
    }
    
    /// <summary>
    /// Set a facial expression by name
    /// </summary>
    public void SetExpression(string expressionName)
    {
        // Handle empty/null expression name
        if (string.IsNullOrEmpty(expressionName))
        {
            return;
        }
        
        // If no expressions defined, silently return (mesh might not have blend shapes)
        if (expressions == null || expressions.Length == 0)
        {
            return;
        }
        
        foreach (var expression in expressions)
        {
            if (expression.name == expressionName)
            {
                SetExpression(expression);
                return;
            }
        }
        
        // Only warn if we actually have expressions but this one wasn't found
        if (expressions.Length > 0)
        {
            Debug.LogWarning($"Expression '{expressionName}' not found.");
        }
    }
    
    /// <summary>
    /// Set a facial expression
    /// </summary>
    public void SetExpression(FacialExpression expression)
    {
        foreach (var blendShape in expression.blendShapes)
        {
            SetBlendShape(blendShape.blendShapeName, blendShape.value);
        }
    }
    
    /// <summary>
    /// Reset all blend shapes to zero
    /// </summary>
    public void ResetExpression()
    {
        currentBlendShapeValues.Clear();
        
        if (faceMesh != null)
        {
            for (int i = 0; i < faceMesh.blendShapeCount; i++)
            {
                faceMeshRenderer.SetBlendShapeWeight(i, 0f);
            }
        }
    }
    
    /// <summary>
    /// Create default expressions for common blend shapes
    /// </summary>
    void CreateDefaultExpressions()
    {
        List<FacialExpression> defaultExpressions = new List<FacialExpression>();
        
        // Neutral expression (no blend shapes)
        FacialExpression neutral = new FacialExpression
        {
            name = "Neutral",
            blendShapes = new FacialExpression.BlendShapeValue[0]
        };
        defaultExpressions.Add(neutral);
        
        // Smile expression
        FacialExpression smile = new FacialExpression
        {
            name = "Smile",
            blendShapes = new FacialExpression.BlendShapeValue[]
            {
                new FacialExpression.BlendShapeValue { blendShapeName = "mouthSmile", value = 1f },
                new FacialExpression.BlendShapeValue { blendShapeName = "eyeSquint", value = 0.5f }
            }
        };
        defaultExpressions.Add(smile);
        
        // Sad expression
        FacialExpression sad = new FacialExpression
        {
            name = "Sad",
            blendShapes = new FacialExpression.BlendShapeValue[]
            {
                new FacialExpression.BlendShapeValue { blendShapeName = "mouthFrown", value = 1f },
                new FacialExpression.BlendShapeValue { blendShapeName = "browDown", value = 0.7f }
            }
        };
        defaultExpressions.Add(sad);
        
        // Surprised expression
        FacialExpression surprised = new FacialExpression
        {
            name = "Surprised",
            blendShapes = new FacialExpression.BlendShapeValue[]
            {
                new FacialExpression.BlendShapeValue { blendShapeName = "mouthOpen", value = 0.8f },
                new FacialExpression.BlendShapeValue { blendShapeName = "browUp", value = 1f },
                new FacialExpression.BlendShapeValue { blendShapeName = "eyeWide", value = 1f }
            }
        };
        defaultExpressions.Add(surprised);
        
        // Happy expression
        FacialExpression happy = new FacialExpression
        {
            name = "Happy",
            blendShapes = new FacialExpression.BlendShapeValue[]
            {
                new FacialExpression.BlendShapeValue { blendShapeName = "mouthSmile", value = 1f },
                new FacialExpression.BlendShapeValue { blendShapeName = "eyeSquint", value = 0.7f },
                new FacialExpression.BlendShapeValue { blendShapeName = "cheekPuff", value = 0.5f }
            }
        };
        defaultExpressions.Add(happy);
        
        expressions = defaultExpressions.ToArray();
    }
    
    /// <summary>
    /// Get list of available blend shape names
    /// </summary>
    public List<string> GetAvailableBlendShapes()
    {
        return new List<string>(blendShapeIndexMap.Keys);
    }
    
    /// <summary>
    /// Get list of available expression names
    /// </summary>
    public List<string> GetAvailableExpressions()
    {
        List<string> expressionNames = new List<string>();
        foreach (var expression in expressions)
        {
            expressionNames.Add(expression.name);
        }
        return expressionNames;
    }
}
