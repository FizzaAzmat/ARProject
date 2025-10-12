using UnityEngine;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.Utilities;
using System.Collections.Generic;

namespace BlockStackingAvatar.EyeTracking
{
    /// <summary>
    /// Advanced eye gaze tracking system for HoloLens 2
    /// Provides gaze data for dynamic avatar behavior
    /// </summary>
    public class EyeGazeTracker : MonoBehaviour, IMixedRealityEyeGazeProvider
    {
        [Header("Gaze Tracking Settings")]
        [SerializeField] private float gazeUpdateFrequency = 30f;
        [SerializeField] private float gazeConfidenceThreshold = 0.5f;
        [SerializeField] private float gazeStabilityThreshold = 0.1f;
        [SerializeField] private int gazeHistorySize = 10;
        
        [Header("Gaze Visualization")]
        [SerializeField] private bool showGazeRay = true;
        [SerializeField] private LineRenderer gazeRayRenderer;
        [SerializeField] private GameObject gazeCursor;
        [SerializeField] private Material gazeRayMaterial;
        
        [Header("Gaze Targets")]
        [SerializeField] private LayerMask gazeTargetLayers = -1;
        [SerializeField] private List<GameObject> trackedObjects = new List<GameObject>();
        
        // Private fields
        private Queue<Vector3> gazeHistory = new Queue<Vector3>();
        private Vector3 currentGazeDirection;
        private Vector3 currentGazeOrigin;
        private float currentGazeConfidence;
        private bool isGazeStable = false;
        private GameObject currentGazeTarget;
        private float lastGazeUpdateTime;
        
        // Events
        public System.Action<GameObject> OnGazeTargetChanged;
        public System.Action<Vector3, Vector3> OnGazeUpdated;
        public System.Action<bool> OnGazeStabilityChanged;
        
        // Properties
        public bool IsEyeTrackingEnabled => CoreServices.InputSystem?.EyeGazeProvider?.IsEyeTrackingEnabled ?? false;
        public bool IsEyeTrackingDataValid => CoreServices.InputSystem?.EyeGazeProvider?.IsEyeTrackingDataValid ?? false;
        public Ray GazeRay => new Ray(currentGazeOrigin, currentGazeDirection);
        public Vector3 GazeDirection => currentGazeDirection;
        public Vector3 GazeOrigin => currentGazeOrigin;
        public float GazeConfidence => currentGazeConfidence;
        public bool IsGazeStable => isGazeStable;
        public GameObject CurrentGazeTarget => currentGazeTarget;
        
        private void Start()
        {
            InitializeGazeTracking();
            SetupGazeVisualization();
        }
        
        private void Update()
        {
            if (Time.time - lastGazeUpdateTime >= 1f / gazeUpdateFrequency)
            {
                UpdateGazeData();
                lastGazeUpdateTime = Time.time;
            }
            
            UpdateGazeVisualization();
            CheckGazeStability();
        }
        
        private void InitializeGazeTracking()
        {
            // Initialize gaze history
            gazeHistory.Clear();
            for (int i = 0; i < gazeHistorySize; i++)
            {
                gazeHistory.Enqueue(Vector3.forward);
            }
            
            // Set initial values
            currentGazeDirection = Vector3.forward;
            currentGazeOrigin = Camera.main?.transform.position ?? Vector3.zero;
            currentGazeConfidence = 0f;
        }
        
        private void SetupGazeVisualization()
        {
            if (showGazeRay)
            {
                if (gazeRayRenderer == null)
                {
                    GameObject gazeRayObject = new GameObject("GazeRay");
                    gazeRayObject.transform.SetParent(transform);
                    gazeRayRenderer = gazeRayObject.AddComponent<LineRenderer>();
                }
                
                gazeRayRenderer.material = gazeRayMaterial ?? CreateDefaultGazeMaterial();
                gazeRayRenderer.startWidth = 0.002f;
                gazeRayRenderer.endWidth = 0.002f;
                gazeRayRenderer.positionCount = 2;
                gazeRayRenderer.enabled = false;
            }
            
            if (gazeCursor == null)
            {
                gazeCursor = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                gazeCursor.name = "GazeCursor";
                gazeCursor.transform.localScale = Vector3.one * 0.02f;
                gazeCursor.GetComponent<Renderer>().material = gazeRayMaterial ?? CreateDefaultGazeMaterial();
                gazeCursor.GetComponent<Collider>().enabled = false;
                gazeCursor.SetActive(false);
            }
        }
        
        private Material CreateDefaultGazeMaterial()
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = Color.cyan;
            mat.SetFloat("_Mode", 3); // Transparent
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            return mat;
        }
        
        private void UpdateGazeData()
        {
            if (!IsEyeTrackingEnabled || !IsEyeTrackingDataValid)
            {
                // Fallback to head gaze
                UpdateHeadGaze();
                return;
            }
            
            // Get eye gaze data from MRTK
            var eyeGazeProvider = CoreServices.InputSystem.EyeGazeProvider;
            if (eyeGazeProvider != null)
            {
                currentGazeOrigin = eyeGazeProvider.GazeOrigin;
                currentGazeDirection = eyeGazeProvider.GazeDirection;
                currentGazeConfidence = eyeGazeProvider.IsEyeTrackingDataValid ? 1f : 0f;
            }
            
            // Add to gaze history
            gazeHistory.Enqueue(currentGazeDirection);
            if (gazeHistory.Count > gazeHistorySize)
            {
                gazeHistory.Dequeue();
            }
            
            // Update gaze target
            UpdateGazeTarget();
            
            // Notify listeners
            OnGazeUpdated?.Invoke(currentGazeOrigin, currentGazeDirection);
        }
        
        private void UpdateHeadGaze()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                currentGazeOrigin = mainCamera.transform.position;
                currentGazeDirection = mainCamera.transform.forward;
                currentGazeConfidence = 0.3f; // Lower confidence for head gaze
            }
        }
        
        private void UpdateGazeTarget()
        {
            RaycastHit hit;
            Ray gazeRay = new Ray(currentGazeOrigin, currentGazeDirection);
            
            if (Physics.Raycast(gazeRay, out hit, Mathf.Infinity, gazeTargetLayers))
            {
                GameObject newTarget = hit.collider.gameObject;
                
                // Check if it's a tracked object
                if (trackedObjects.Contains(newTarget) || IsTrackedObject(newTarget))
                {
                    if (currentGazeTarget != newTarget)
                    {
                        currentGazeTarget = newTarget;
                        OnGazeTargetChanged?.Invoke(newTarget);
                    }
                }
                else
                {
                    if (currentGazeTarget != null)
                    {
                        currentGazeTarget = null;
                        OnGazeTargetChanged?.Invoke(null);
                    }
                }
            }
            else
            {
                if (currentGazeTarget != null)
                {
                    currentGazeTarget = null;
                    OnGazeTargetChanged?.Invoke(null);
                }
            }
        }
        
        private bool IsTrackedObject(GameObject obj)
        {
            // Check if object has specific components that make it trackable
            return obj.GetComponent<BlockStackingAvatar.Blocks.StackableBlock>() != null ||
                   obj.GetComponent<AvatarController>() != null ||
                   obj.CompareTag("GazeTarget");
        }
        
        private void CheckGazeStability()
        {
            if (gazeHistory.Count < gazeHistorySize) return;
            
            Vector3 averageGaze = Vector3.zero;
            foreach (Vector3 gaze in gazeHistory)
            {
                averageGaze += gaze;
            }
            averageGaze /= gazeHistory.Count;
            
            float stability = 1f - Vector3.Distance(currentGazeDirection, averageGaze);
            bool wasStable = isGazeStable;
            isGazeStable = stability > gazeStabilityThreshold && currentGazeConfidence > gazeConfidenceThreshold;
            
            if (wasStable != isGazeStable)
            {
                OnGazeStabilityChanged?.Invoke(isGazeStable);
            }
        }
        
        private void UpdateGazeVisualization()
        {
            if (!showGazeRay) return;
            
            bool shouldShow = currentGazeConfidence > gazeConfidenceThreshold;
            
            if (gazeRayRenderer != null)
            {
                gazeRayRenderer.enabled = shouldShow;
                if (shouldShow)
                {
                    gazeRayRenderer.SetPosition(0, currentGazeOrigin);
                    gazeRayRenderer.SetPosition(1, currentGazeOrigin + currentGazeDirection * 2f);
                    
                    // Update color based on confidence
                    Color rayColor = Color.Lerp(Color.red, Color.green, currentGazeConfidence);
                    gazeRayRenderer.material.color = rayColor;
                }
            }
            
            if (gazeCursor != null)
            {
                gazeCursor.SetActive(shouldShow && currentGazeTarget != null);
                if (shouldShow && currentGazeTarget != null)
                {
                    RaycastHit hit;
                    Ray gazeRay = new Ray(currentGazeOrigin, currentGazeDirection);
                    if (Physics.Raycast(gazeRay, out hit))
                    {
                        gazeCursor.transform.position = hit.point;
                    }
                }
            }
        }
        
        public void AddTrackedObject(GameObject obj)
        {
            if (!trackedObjects.Contains(obj))
            {
                trackedObjects.Add(obj);
            }
        }
        
        public void RemoveTrackedObject(GameObject obj)
        {
            trackedObjects.Remove(obj);
        }
        
        public Vector3 GetGazeDirectionToObject(GameObject target)
        {
            if (target == null) return Vector3.zero;
            
            Vector3 direction = (target.transform.position - currentGazeOrigin).normalized;
            return direction;
        }
        
        public bool IsGazingAtObject(GameObject target, float angleThreshold = 15f)
        {
            if (target == null) return false;
            
            Vector3 directionToTarget = GetGazeDirectionToObject(target);
            float angle = Vector3.Angle(currentGazeDirection, directionToTarget);
            
            return angle < angleThreshold && currentGazeConfidence > gazeConfidenceThreshold;
        }
        
        public float GetGazeDurationOnObject(GameObject target)
        {
            // This would require additional tracking of gaze duration
            // Implementation depends on specific requirements
            return 0f;
        }
        
        private void OnDestroy()
        {
            if (gazeRayRenderer != null)
            {
                DestroyImmediate(gazeRayRenderer.gameObject);
            }
            
            if (gazeCursor != null)
            {
                DestroyImmediate(gazeCursor);
            }
        }
    }
}
