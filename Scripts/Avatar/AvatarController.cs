using UnityEngine;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.Utilities;
using System.Collections;

namespace BlockStackingAvatar.Avatar
{
    /// <summary>
    /// Main controller for the embodied avatar system
    /// Handles both static and dynamic avatar behaviors
    /// </summary>
    public class AvatarController : MonoBehaviour, IMixedRealityEyeGazeProvider
    {
        [Header("Avatar Configuration")]
        [SerializeField] private AvatarType avatarType = AvatarType.Static;
        [SerializeField] private Transform avatarTransform;
        [SerializeField] private Animator avatarAnimator;
        [SerializeField] private AudioSource avatarAudioSource;
        
        [Header("Dynamic Avatar Settings")]
        [SerializeField] private float gazeResponseSpeed = 2.0f;
        [SerializeField] private float maxDistanceFromUser = 2.0f;
        [SerializeField] private float minDistanceFromUser = 0.8f;
        [SerializeField] private LayerMask groundLayerMask = 1;
        
        [Header("Guidance Settings")]
        [SerializeField] private GuidanceMode currentGuidanceMode = GuidanceMode.Instruction;
        [SerializeField] private float guidanceUpdateInterval = 1.0f;
        
        // Private fields
        private Camera userCamera;
        private Vector3 targetPosition;
        private Quaternion targetRotation;
        private bool isGazingAtAvatar = false;
        private Coroutine guidanceCoroutine;
        private IGuidanceProvider guidanceProvider;
        
        // Events
        public System.Action<GuidanceMode> OnGuidanceModeChanged;
        public System.Action<bool> OnGazeStateChanged;
        
        public enum AvatarType
        {
            Static,
            Dynamic
        }
        
        public enum GuidanceMode
        {
            Instruction,
            Correction,
            Encouragement,
            Completion
        }
        
        private void Start()
        {
            InitializeAvatar();
            SetupGuidanceProvider();
        }
        
        private void Update()
        {
            if (avatarType == AvatarType.Dynamic)
            {
                UpdateDynamicAvatar();
            }
            
            UpdateAvatarAnimation();
        }
        
        private void InitializeAvatar()
        {
            userCamera = Camera.main;
            if (userCamera == null)
            {
                userCamera = FindObjectOfType<Camera>();
            }
            
            if (avatarTransform == null)
            {
                avatarTransform = transform;
            }
            
            if (avatarAnimator == null)
            {
                avatarAnimator = GetComponent<Animator>();
            }
            
            if (avatarAudioSource == null)
            {
                avatarAudioSource = GetComponent<AudioSource>();
            }
            
            // Set initial position for static avatar
            if (avatarType == AvatarType.Static)
            {
                SetStaticPosition();
            }
        }
        
        private void SetupGuidanceProvider()
        {
            guidanceProvider = GetComponent<IGuidanceProvider>();
            if (guidanceProvider == null)
            {
                guidanceProvider = gameObject.AddComponent<DefaultGuidanceProvider>();
            }
            
            StartGuidanceSystem();
        }
        
        private void SetStaticPosition()
        {
            if (userCamera != null)
            {
                Vector3 cameraForward = userCamera.transform.forward;
                cameraForward.y = 0; // Keep avatar at ground level
                cameraForward.Normalize();
                
                targetPosition = userCamera.transform.position + cameraForward * 1.5f;
                targetPosition.y = 0; // Ground level
                
                avatarTransform.position = targetPosition;
                avatarTransform.LookAt(userCamera.transform);
            }
        }
        
        private void UpdateDynamicAvatar()
        {
            if (userCamera == null) return;
            
            // Get eye gaze direction
            Vector3 gazeDirection = GetEyeGazeDirection();
            
            // Calculate target position based on gaze
            Vector3 gazeTarget = userCamera.transform.position + gazeDirection * 1.5f;
            gazeTarget.y = 0; // Keep on ground level
            
            // Clamp distance from user
            Vector3 directionToTarget = gazeTarget - userCamera.transform.position;
            float distance = directionToTarget.magnitude;
            
            if (distance > maxDistanceFromUser)
            {
                directionToTarget = directionToTarget.normalized * maxDistanceFromUser;
                gazeTarget = userCamera.transform.position + directionToTarget;
            }
            else if (distance < minDistanceFromUser)
            {
                directionToTarget = directionToTarget.normalized * minDistanceFromUser;
                gazeTarget = userCamera.transform.position + directionToTarget;
            }
            
            targetPosition = gazeTarget;
            targetRotation = Quaternion.LookRotation(userCamera.transform.position - targetPosition);
            
            // Smooth movement
            avatarTransform.position = Vector3.Lerp(avatarTransform.position, targetPosition, 
                gazeResponseSpeed * Time.deltaTime);
            avatarTransform.rotation = Quaternion.Lerp(avatarTransform.rotation, targetRotation, 
                gazeResponseSpeed * Time.deltaTime);
        }
        
        private Vector3 GetEyeGazeDirection()
        {
            // Use MRTK eye tracking if available
            if (CoreServices.InputSystem?.EyeGazeProvider?.IsEyeTrackingEnabled == true)
            {
                return CoreServices.InputSystem.EyeGazeProvider.GazeDirection;
            }
            
            // Fallback to head gaze
            return userCamera.transform.forward;
        }
        
        private void UpdateAvatarAnimation()
        {
            if (avatarAnimator == null) return;
            
            // Update animation parameters based on current state
            avatarAnimator.SetBool("IsGazingAtAvatar", isGazingAtAvatar);
            avatarAnimator.SetInteger("GuidanceMode", (int)currentGuidanceMode);
        }
        
        private void StartGuidanceSystem()
        {
            if (guidanceCoroutine != null)
            {
                StopCoroutine(guidanceCoroutine);
            }
            
            guidanceCoroutine = StartCoroutine(GuidanceUpdateLoop());
        }
        
        private IEnumerator GuidanceUpdateLoop()
        {
            while (true)
            {
                yield return new WaitForSeconds(guidanceUpdateInterval);
                
                if (guidanceProvider != null)
                {
                    GuidanceMode newMode = guidanceProvider.GetCurrentGuidanceMode();
                    if (newMode != currentGuidanceMode)
                    {
                        SetGuidanceMode(newMode);
                    }
                    
                    guidanceProvider.ProvideGuidance(currentGuidanceMode);
                }
            }
        }
        
        public void SetGuidanceMode(GuidanceMode mode)
        {
            if (currentGuidanceMode != mode)
            {
                currentGuidanceMode = mode;
                OnGuidanceModeChanged?.Invoke(mode);
                
                // Trigger appropriate animation
                if (avatarAnimator != null)
                {
                    avatarAnimator.SetTrigger($"Guidance_{mode}");
                }
            }
        }
        
        public void SetGazeState(bool isGazing)
        {
            if (isGazingAtAvatar != isGazing)
            {
                isGazingAtAvatar = isGazing;
                OnGazeStateChanged?.Invoke(isGazing);
            }
        }
        
        public void PlayGuidanceAudio(AudioClip clip)
        {
            if (avatarAudioSource != null && clip != null)
            {
                avatarAudioSource.PlayOneShot(clip);
            }
        }
        
        public void SwitchAvatarType(AvatarType newType)
        {
            avatarType = newType;
            
            if (newType == AvatarType.Static)
            {
                SetStaticPosition();
            }
        }
        
        // IMixedRealityEyeGazeProvider implementation
        public bool IsEyeTrackingEnabled => CoreServices.InputSystem?.EyeGazeProvider?.IsEyeTrackingEnabled ?? false;
        public bool IsEyeTrackingDataValid => CoreServices.InputSystem?.EyeGazeProvider?.IsEyeTrackingDataValid ?? false;
        public Ray GazeRay => CoreServices.InputSystem?.EyeGazeProvider?.GazeRay ?? new Ray();
        public Vector3 GazeDirection => GetEyeGazeDirection();
        public Vector3 GazeOrigin => userCamera?.transform.position ?? Vector3.zero;
    }
}
