using UnityEngine;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.Input;
using TMPro;
using System.Collections;

namespace BlockStackingAvatar.UI
{
    /// <summary>
    /// HoloLens 2 specific UI system with spatial UI elements
    /// Handles 3D UI placement and interaction
    /// </summary>
    public class HoloLensUI : MonoBehaviour
    {
        [Header("Spatial UI Elements")]
        [SerializeField] private GameObject mainMenuCanvas;
        [SerializeField] private GameObject experimentCanvas;
        [SerializeField] private GameObject resultsCanvas;
        [SerializeField] private GameObject settingsCanvas;
        
        [Header("UI Positioning")]
        [SerializeField] private float uiDistance = 2.0f;
        [SerializeField] private float uiHeight = 1.5f;
        [SerializeField] private bool followUser = true;
        [SerializeField] private float followSpeed = 2.0f;
        
        [Header("Interactive Elements")]
        [SerializeField] private Interactable startButton;
        [SerializeField] private Interactable resetButton;
        [SerializeField] private Interactable pauseButton;
        [SerializeField] private Interactable stopButton;
        [SerializeField] private Interactable avatarTypeButton;
        [SerializeField] private Interactable eyeTrackingToggle;
        
        [Header("Information Displays")]
        [SerializeField] private TextMeshPro scoreDisplay;
        [SerializeField] private TextMeshPro heightDisplay;
        [SerializeField] private TextMeshPro timeDisplay;
        [SerializeField] private TextMeshPro guidanceDisplay;
        [SerializeField] private TextMeshPro voiceCommandDisplay;
        
        [Header("Visual Feedback")]
        [SerializeField] private GameObject successIndicator;
        [SerializeField] private GameObject errorIndicator;
        [SerializeField] private GameObject progressIndicator;
        [SerializeField] private Material successMaterial;
        [SerializeField] private Material errorMaterial;
        [SerializeField] private Material defaultMaterial;
        
        [Header("Audio")]
        [SerializeField] private AudioClip buttonClickSound;
        [SerializeField] private AudioClip successSound;
        [SerializeField] private AudioClip errorSound;
        [SerializeField] private AudioSource audioSource;
        
        // Private fields
        private Camera userCamera;
        private Vector3 targetUIPosition;
        private bool isUIVisible = true;
        private Coroutine uiFollowCoroutine;
        private Coroutine feedbackCoroutine;
        
        // Events
        public System.Action OnStartExperimentRequested;
        public System.Action OnResetExperimentRequested;
        public System.Action OnPauseExperimentRequested;
        public System.Action OnStopExperimentRequested;
        public System.Action OnAvatarTypeChangeRequested;
        public System.Action OnEyeTrackingToggleRequested;
        
        private void Start()
        {
            InitializeUI();
            SetupEventListeners();
            PositionUI();
        }
        
        private void Update()
        {
            if (followUser && isUIVisible)
            {
                UpdateUIPosition();
            }
        }
        
        private void InitializeUI()
        {
            userCamera = Camera.main;
            if (userCamera == null)
            {
                userCamera = FindObjectOfType<Camera>();
            }
            
            // Setup audio source
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            
            // Initialize UI state
            ShowMainMenu();
        }
        
        private void SetupEventListeners()
        {
            // Button event listeners
            if (startButton != null)
            {
                startButton.OnClick.AddListener(OnStartButtonClicked);
            }
            
            if (resetButton != null)
            {
                resetButton.OnClick.AddListener(OnResetButtonClicked);
            }
            
            if (pauseButton != null)
            {
                pauseButton.OnClick.AddListener(OnPauseButtonClicked);
            }
            
            if (stopButton != null)
            {
                stopButton.OnClick.AddListener(OnStopButtonClicked);
            }
            
            if (avatarTypeButton != null)
            {
                avatarTypeButton.OnClick.AddListener(OnAvatarTypeButtonClicked);
            }
            
            if (eyeTrackingToggle != null)
            {
                eyeTrackingToggle.OnClick.AddListener(OnEyeTrackingToggleClicked);
            }
        }
        
        private void PositionUI()
        {
            if (userCamera == null) return;
            
            // Calculate UI position in front of user
            Vector3 cameraForward = userCamera.transform.forward;
            cameraForward.y = 0; // Keep UI at eye level
            cameraForward.Normalize();
            
            targetUIPosition = userCamera.transform.position + cameraForward * uiDistance;
            targetUIPosition.y = userCamera.transform.position.y + uiHeight;
            
            // Position all canvases
            PositionCanvas(mainMenuCanvas);
            PositionCanvas(experimentCanvas);
            PositionCanvas(resultsCanvas);
            PositionCanvas(settingsCanvas);
        }
        
        private void PositionCanvas(GameObject canvas)
        {
            if (canvas != null)
            {
                canvas.transform.position = targetUIPosition;
                canvas.transform.LookAt(userCamera.transform);
                canvas.transform.Rotate(0, 180, 0); // Face the user
            }
        }
        
        private void UpdateUIPosition()
        {
            if (userCamera == null) return;
            
            Vector3 cameraForward = userCamera.transform.forward;
            cameraForward.y = 0;
            cameraForward.Normalize();
            
            Vector3 newTargetPosition = userCamera.transform.position + cameraForward * uiDistance;
            newTargetPosition.y = userCamera.transform.position.y + uiHeight;
            
            targetUIPosition = Vector3.Lerp(targetUIPosition, newTargetPosition, followSpeed * Time.deltaTime);
            
            // Update all visible canvases
            if (mainMenuCanvas != null && mainMenuCanvas.activeInHierarchy)
            {
                mainMenuCanvas.transform.position = targetUIPosition;
                mainMenuCanvas.transform.LookAt(userCamera.transform);
                mainMenuCanvas.transform.Rotate(0, 180, 0);
            }
            
            if (experimentCanvas != null && experimentCanvas.activeInHierarchy)
            {
                experimentCanvas.transform.position = targetUIPosition;
                experimentCanvas.transform.LookAt(userCamera.transform);
                experimentCanvas.transform.Rotate(0, 180, 0);
            }
            
            if (resultsCanvas != null && resultsCanvas.activeInHierarchy)
            {
                resultsCanvas.transform.position = targetUIPosition;
                resultsCanvas.transform.LookAt(userCamera.transform);
                resultsCanvas.transform.Rotate(0, 180, 0);
            }
            
            if (settingsCanvas != null && settingsCanvas.activeInHierarchy)
            {
                settingsCanvas.transform.position = targetUIPosition;
                settingsCanvas.transform.LookAt(userCamera.transform);
                settingsCanvas.transform.Rotate(0, 180, 0);
            }
        }
        
        // UI Panel Management
        public void ShowMainMenu()
        {
            SetCanvasActive(mainMenuCanvas, true);
            SetCanvasActive(experimentCanvas, false);
            SetCanvasActive(resultsCanvas, false);
            SetCanvasActive(settingsCanvas, false);
        }
        
        public void ShowExperiment()
        {
            SetCanvasActive(mainMenuCanvas, false);
            SetCanvasActive(experimentCanvas, true);
            SetCanvasActive(resultsCanvas, false);
            SetCanvasActive(settingsCanvas, false);
        }
        
        public void ShowResults()
        {
            SetCanvasActive(mainMenuCanvas, false);
            SetCanvasActive(experimentCanvas, false);
            SetCanvasActive(resultsCanvas, true);
            SetCanvasActive(settingsCanvas, false);
        }
        
        public void ShowSettings()
        {
            SetCanvasActive(mainMenuCanvas, false);
            SetCanvasActive(experimentCanvas, false);
            SetCanvasActive(resultsCanvas, false);
            SetCanvasActive(settingsCanvas, true);
        }
        
        private void SetCanvasActive(GameObject canvas, bool active)
        {
            if (canvas != null)
            {
                canvas.SetActive(active);
            }
        }
        
        // Button Event Handlers
        private void OnStartButtonClicked()
        {
            PlayAudio(buttonClickSound);
            OnStartExperimentRequested?.Invoke();
            ShowExperiment();
        }
        
        private void OnResetButtonClicked()
        {
            PlayAudio(buttonClickSound);
            OnResetExperimentRequested?.Invoke();
        }
        
        private void OnPauseButtonClicked()
        {
            PlayAudio(buttonClickSound);
            OnPauseExperimentRequested?.Invoke();
        }
        
        private void OnStopButtonClicked()
        {
            PlayAudio(buttonClickSound);
            OnStopExperimentRequested?.Invoke();
            ShowMainMenu();
        }
        
        private void OnAvatarTypeButtonClicked()
        {
            PlayAudio(buttonClickSound);
            OnAvatarTypeChangeRequested?.Invoke();
        }
        
        private void OnEyeTrackingToggleClicked()
        {
            PlayAudio(buttonClickSound);
            OnEyeTrackingToggleRequested?.Invoke();
        }
        
        // Information Display Methods
        public void UpdateScoreDisplay(int score)
        {
            if (scoreDisplay != null)
            {
                scoreDisplay.text = $"Score: {score}";
            }
        }
        
        public void UpdateHeightDisplay(int currentHeight, int targetHeight)
        {
            if (heightDisplay != null)
            {
                heightDisplay.text = $"Height: {currentHeight}/{targetHeight}";
            }
        }
        
        public void UpdateTimeDisplay(float timeRemaining)
        {
            if (timeDisplay != null)
            {
                if (timeRemaining == float.MaxValue)
                {
                    timeDisplay.text = "No Time Limit";
                }
                else
                {
                    int minutes = Mathf.FloorToInt(timeRemaining / 60f);
                    int seconds = Mathf.FloorToInt(timeRemaining % 60f);
                    timeDisplay.text = $"Time: {minutes:00}:{seconds:00}";
                }
            }
        }
        
        public void UpdateGuidanceDisplay(string guidanceText)
        {
            if (guidanceDisplay != null)
            {
                guidanceDisplay.text = guidanceText;
            }
        }
        
        public void UpdateVoiceCommandDisplay(string command)
        {
            if (voiceCommandDisplay != null)
            {
                voiceCommandDisplay.text = $"Voice Command: {command}";
                
                // Clear after 3 seconds
                if (feedbackCoroutine != null)
                {
                    StopCoroutine(feedbackCoroutine);
                }
                feedbackCoroutine = StartCoroutine(ClearVoiceCommandDisplay());
            }
        }
        
        private IEnumerator ClearVoiceCommandDisplay()
        {
            yield return new WaitForSeconds(3f);
            if (voiceCommandDisplay != null)
            {
                voiceCommandDisplay.text = "";
            }
        }
        
        // Visual Feedback Methods
        public void ShowSuccessFeedback()
        {
            if (successIndicator != null)
            {
                successIndicator.SetActive(true);
                StartCoroutine(HideFeedbackAfterDelay(successIndicator, 2f));
            }
            
            PlayAudio(successSound);
        }
        
        public void ShowErrorFeedback()
        {
            if (errorIndicator != null)
            {
                errorIndicator.SetActive(true);
                StartCoroutine(HideFeedbackAfterDelay(errorIndicator, 2f));
            }
            
            PlayAudio(errorSound);
        }
        
        public void ShowProgressFeedback(float progress)
        {
            if (progressIndicator != null)
            {
                progressIndicator.SetActive(true);
                
                // Update progress indicator appearance
                Renderer renderer = progressIndicator.GetComponent<Renderer>();
                if (renderer != null)
                {
                    if (progress >= 1f)
                    {
                        renderer.material = successMaterial;
                    }
                    else if (progress >= 0.7f)
                    {
                        renderer.material = defaultMaterial;
                    }
                    else
                    {
                        renderer.material = errorMaterial;
                    }
                }
                
                StartCoroutine(HideFeedbackAfterDelay(progressIndicator, 1f));
            }
        }
        
        private IEnumerator HideFeedbackAfterDelay(GameObject feedback, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (feedback != null)
            {
                feedback.SetActive(false);
            }
        }
        
        // Utility Methods
        private void PlayAudio(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
        
        public void SetUIVisible(bool visible)
        {
            isUIVisible = visible;
            
            if (mainMenuCanvas != null) mainMenuCanvas.SetActive(visible && mainMenuCanvas.activeInHierarchy);
            if (experimentCanvas != null) experimentCanvas.SetActive(visible && experimentCanvas.activeInHierarchy);
            if (resultsCanvas != null) resultsCanvas.SetActive(visible && resultsCanvas.activeInHierarchy);
            if (settingsCanvas != null) settingsCanvas.SetActive(visible && settingsCanvas.activeInHierarchy);
        }
        
        public void SetFollowUser(bool follow)
        {
            followUser = follow;
        }
        
        public void SetUIDistance(float distance)
        {
            uiDistance = distance;
            PositionUI();
        }
        
        public void SetUIHeight(float height)
        {
            uiHeight = height;
            PositionUI();
        }
        
        // Voice Command Integration
        public void OnVoiceCommandRecognized(string command)
        {
            UpdateVoiceCommandDisplay(command);
        }
        
        public void OnVoiceCommandExecuted(string command)
        {
            ShowSuccessFeedback();
        }
        
        public void OnVoiceCommandFailed(string command)
        {
            ShowErrorFeedback();
        }
        
        private void OnDestroy()
        {
            // Clean up coroutines
            if (feedbackCoroutine != null)
            {
                StopCoroutine(feedbackCoroutine);
            }
            
            if (uiFollowCoroutine != null)
            {
                StopCoroutine(uiFollowCoroutine);
            }
        }
    }
}
