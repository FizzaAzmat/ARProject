using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Microsoft.MixedReality.Toolkit.UI;
using System.Collections;

namespace BlockStackingAvatar.UI
{
    /// <summary>
    /// Main UI controller for the block stacking experiment
    /// Handles all user interface elements and interactions
    /// </summary>
    public class ExperimentUI : MonoBehaviour
    {
        [Header("Main UI Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject experimentPanel;
        [SerializeField] private GameObject resultsPanel;
        [SerializeField] private GameObject settingsPanel;
        
        [Header("Experiment Controls")]
        [SerializeField] private Button startExperimentButton;
        [SerializeField] private Button resetExperimentButton;
        [SerializeField] private Button pauseExperimentButton;
        [SerializeField] private Button stopExperimentButton;
        
        [Header("Avatar Controls")]
        [SerializeField] private Button switchAvatarTypeButton;
        [SerializeField] private Toggle enableEyeTrackingToggle;
        [SerializeField] private Slider avatarDistanceSlider;
        [SerializeField] private Toggle showGazeRayToggle;
        
        [Header("Experiment Information")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI towerHeightText;
        [SerializeField] private TextMeshProUGUI timeRemainingText;
        [SerializeField] private TextMeshProUGUI blocksRemainingText;
        [SerializeField] private TextMeshProUGUI guidanceText;
        
        [Header("Progress Indicators")]
        [SerializeField] private Slider progressSlider;
        [SerializeField] private Image progressFillImage;
        [SerializeField] private GameObject[] towerHeightIndicators;
        
        [Header("Results Display")]
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private TextMeshProUGUI completionTimeText;
        [SerializeField] private TextMeshProUGUI blocksUsedText;
        [SerializeField] private TextMeshProUGUI accuracyText;
        
        [Header("Settings")]
        [SerializeField] private Slider experimentTimeSlider;
        [SerializeField] private Slider targetHeightSlider;
        [SerializeField] private Dropdown experimentModeDropdown;
        [SerializeField] private Toggle enableAudioToggle;
        [SerializeField] private Toggle enableHapticToggle;
        
        [Header("Visual Feedback")]
        [SerializeField] private GameObject successEffect;
        [SerializeField] private GameObject errorEffect;
        [SerializeField] private GameObject completionEffect;
        
        // Private fields
        private BlockStackingAvatar.Blocks.BlockStackingExperiment experiment;
        private BlockStackingAvatar.Avatar.AvatarController avatarController;
        private BlockStackingAvatar.EyeTracking.EyeGazeTracker eyeGazeTracker;
        private bool isExperimentPaused = false;
        private Coroutine guidanceUpdateCoroutine;
        
        // Events
        public System.Action OnExperimentStartRequested;
        public System.Action OnExperimentResetRequested;
        public System.Action OnExperimentPauseRequested;
        public System.Action OnExperimentStopRequested;
        public System.Action<BlockStackingAvatar.Avatar.AvatarController.AvatarType> OnAvatarTypeChangeRequested;
        
        private void Start()
        {
            InitializeUI();
            SetupEventListeners();
            FindRequiredComponents();
        }
        
        private void InitializeUI()
        {
            // Set initial panel states
            ShowMainMenu();
            
            // Initialize UI elements
            if (progressSlider != null)
            {
                progressSlider.value = 0f;
            }
            
            if (avatarDistanceSlider != null)
            {
                avatarDistanceSlider.value = 1.5f;
            }
            
            if (experimentTimeSlider != null)
            {
                experimentTimeSlider.value = 300f; // 5 minutes default
            }
            
            if (targetHeightSlider != null)
            {
                targetHeightSlider.value = 5f;
            }
            
            // Setup dropdown options
            if (experimentModeDropdown != null)
            {
                experimentModeDropdown.ClearOptions();
                experimentModeDropdown.AddOptions(new System.Collections.Generic.List<string>
                {
                    "Free Play",
                    "Tutorial",
                    "Challenge",
                    "Assessment"
                });
            }
        }
        
        private void SetupEventListeners()
        {
            // Experiment control buttons
            if (startExperimentButton != null)
                startExperimentButton.onClick.AddListener(StartExperiment);
            
            if (resetExperimentButton != null)
                resetExperimentButton.onClick.AddListener(ResetExperiment);
            
            if (pauseExperimentButton != null)
                pauseExperimentButton.onClick.AddListener(PauseExperiment);
            
            if (stopExperimentButton != null)
                stopExperimentButton.onClick.AddListener(StopExperiment);
            
            // Avatar control buttons
            if (switchAvatarTypeButton != null)
                switchAvatarTypeButton.onClick.AddListener(SwitchAvatarType);
            
            if (enableEyeTrackingToggle != null)
                enableEyeTrackingToggle.onValueChanged.AddListener(OnEyeTrackingToggleChanged);
            
            if (avatarDistanceSlider != null)
                avatarDistanceSlider.onValueChanged.AddListener(OnAvatarDistanceChanged);
            
            if (showGazeRayToggle != null)
                showGazeRayToggle.onValueChanged.AddListener(OnShowGazeRayToggleChanged);
            
            // Settings
            if (experimentTimeSlider != null)
                experimentTimeSlider.onValueChanged.AddListener(OnExperimentTimeChanged);
            
            if (targetHeightSlider != null)
                targetHeightSlider.onValueChanged.AddListener(OnTargetHeightChanged);
            
            if (experimentModeDropdown != null)
                experimentModeDropdown.onValueChanged.AddListener(OnExperimentModeChanged);
            
            if (enableAudioToggle != null)
                enableAudioToggle.onValueChanged.AddListener(OnAudioToggleChanged);
            
            if (enableHapticToggle != null)
                enableHapticToggle.onValueChanged.AddListener(OnHapticToggleChanged);
        }
        
        private void FindRequiredComponents()
        {
            experiment = FindObjectOfType<BlockStackingAvatar.Blocks.BlockStackingExperiment>();
            avatarController = FindObjectOfType<BlockStackingAvatar.Avatar.AvatarController>();
            eyeGazeTracker = FindObjectOfType<BlockStackingAvatar.EyeTracking.EyeGazeTracker>();
            
            if (experiment != null)
            {
                // Subscribe to experiment events
                experiment.OnExperimentStarted += OnExperimentStarted;
                experiment.OnExperimentCompleted += OnExperimentCompleted;
                experiment.OnExperimentFailed += OnExperimentFailed;
                experiment.OnScoreChanged += OnScoreChanged;
                experiment.OnTowerHeightChanged += OnTowerHeightChanged;
                experiment.OnTimeRemainingChanged += OnTimeRemainingChanged;
            }
            
            if (avatarController != null)
            {
                // Subscribe to avatar events
                avatarController.OnGuidanceModeChanged += OnGuidanceModeChanged;
            }
        }
        
        private void Update()
        {
            UpdateUIElements();
        }
        
        private void UpdateUIElements()
        {
            if (experiment == null) return;
            
            // Update experiment information
            UpdateScoreDisplay();
            UpdateTowerHeightDisplay();
            UpdateTimeRemainingDisplay();
            UpdateBlocksRemainingDisplay();
            UpdateProgressDisplay();
        }
        
        private void UpdateScoreDisplay()
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {experiment.CurrentScore}";
            }
        }
        
        private void UpdateTowerHeightDisplay()
        {
            if (towerHeightText != null)
            {
                towerHeightText.text = $"Height: {experiment.CurrentTowerHeight}/{experiment.TargetTowerHeight}";
            }
            
            // Update tower height indicators
            if (towerHeightIndicators != null)
            {
                for (int i = 0; i < towerHeightIndicators.Length; i++)
                {
                    if (towerHeightIndicators[i] != null)
                    {
                        towerHeightIndicators[i].SetActive(i < experiment.CurrentTowerHeight);
                    }
                }
            }
        }
        
        private void UpdateTimeRemainingDisplay()
        {
            if (timeRemainingText != null)
            {
                float timeRemaining = experiment.TimeRemaining;
                if (timeRemaining == float.MaxValue)
                {
                    timeRemainingText.text = "No Time Limit";
                }
                else
                {
                    int minutes = Mathf.FloorToInt(timeRemaining / 60f);
                    int seconds = Mathf.FloorToInt(timeRemaining % 60f);
                    timeRemainingText.text = $"Time: {minutes:00}:{seconds:00}";
                }
            }
        }
        
        private void UpdateBlocksRemainingDisplay()
        {
            if (blocksRemainingText != null)
            {
                int totalBlocks = experiment.StackedBlocks.Count + (experiment.StackedBlocks.Count > 0 ? 0 : 5); // Estimate
                int usedBlocks = experiment.StackedBlocks.Count;
                blocksRemainingText.text = $"Blocks: {usedBlocks}/{totalBlocks}";
            }
        }
        
        private void UpdateProgressDisplay()
        {
            if (progressSlider != null)
            {
                float progress = (float)experiment.CurrentTowerHeight / experiment.TargetTowerHeight;
                progressSlider.value = Mathf.Clamp01(progress);
                
                // Update progress bar color
                if (progressFillImage != null)
                {
                    if (progress >= 1f)
                    {
                        progressFillImage.color = Color.green;
                    }
                    else if (progress >= 0.7f)
                    {
                        progressFillImage.color = Color.yellow;
                    }
                    else
                    {
                        progressFillImage.color = Color.blue;
                    }
                }
            }
        }
        
        // UI Panel Management
        public void ShowMainMenu()
        {
            SetPanelActive(mainMenuPanel, true);
            SetPanelActive(experimentPanel, false);
            SetPanelActive(resultsPanel, false);
            SetPanelActive(settingsPanel, false);
        }
        
        public void ShowExperiment()
        {
            SetPanelActive(mainMenuPanel, false);
            SetPanelActive(experimentPanel, true);
            SetPanelActive(resultsPanel, false);
            SetPanelActive(settingsPanel, false);
        }
        
        public void ShowResults()
        {
            SetPanelActive(mainMenuPanel, false);
            SetPanelActive(experimentPanel, false);
            SetPanelActive(resultsPanel, true);
            SetPanelActive(settingsPanel, false);
        }
        
        public void ShowSettings()
        {
            SetPanelActive(mainMenuPanel, false);
            SetPanelActive(experimentPanel, false);
            SetPanelActive(resultsPanel, false);
            SetPanelActive(settingsPanel, true);
        }
        
        private void SetPanelActive(GameObject panel, bool active)
        {
            if (panel != null)
            {
                panel.SetActive(active);
            }
        }
        
        // Button Event Handlers
        private void StartExperiment()
        {
            OnExperimentStartRequested?.Invoke();
            ShowExperiment();
        }
        
        private void ResetExperiment()
        {
            OnExperimentResetRequested?.Invoke();
        }
        
        private void PauseExperiment()
        {
            isExperimentPaused = !isExperimentPaused;
            OnExperimentPauseRequested?.Invoke();
            
            if (pauseExperimentButton != null)
            {
                TextMeshProUGUI buttonText = pauseExperimentButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = isExperimentPaused ? "Resume" : "Pause";
                }
            }
        }
        
        private void StopExperiment()
        {
            OnExperimentStopRequested?.Invoke();
            ShowMainMenu();
        }
        
        private void SwitchAvatarType()
        {
            if (avatarController != null)
            {
                var currentType = avatarController.avatarType;
                var newType = currentType == BlockStackingAvatar.Avatar.AvatarController.AvatarType.Static ?
                    BlockStackingAvatar.Avatar.AvatarController.AvatarType.Dynamic :
                    BlockStackingAvatar.Avatar.AvatarController.AvatarType.Static;
                
                OnAvatarTypeChangeRequested?.Invoke(newType);
            }
        }
        
        // Settings Event Handlers
        private void OnEyeTrackingToggleChanged(bool enabled)
        {
            if (eyeGazeTracker != null)
            {
                eyeGazeTracker.showGazeRay = enabled;
            }
        }
        
        private void OnAvatarDistanceChanged(float distance)
        {
            if (avatarController != null)
            {
                avatarController.maxDistanceFromUser = distance;
            }
        }
        
        private void OnShowGazeRayToggleChanged(bool show)
        {
            if (eyeGazeTracker != null)
            {
                eyeGazeTracker.showGazeRay = show;
            }
        }
        
        private void OnExperimentTimeChanged(float time)
        {
            if (experiment != null)
            {
                experiment.SetTimeLimit(time);
            }
        }
        
        private void OnTargetHeightChanged(float height)
        {
            if (experiment != null)
            {
                experiment.SetTargetTowerHeight(Mathf.RoundToInt(height));
            }
        }
        
        private void OnExperimentModeChanged(int modeIndex)
        {
            if (experiment != null)
            {
                var mode = (BlockStackingAvatar.Blocks.BlockStackingExperiment.ExperimentMode)modeIndex;
                experiment.SetExperimentMode(mode);
            }
        }
        
        private void OnAudioToggleChanged(bool enabled)
        {
            // Handle audio settings
            AudioListener.volume = enabled ? 1f : 0f;
        }
        
        private void OnHapticToggleChanged(bool enabled)
        {
            // Handle haptic feedback settings
            // Implementation depends on specific haptic system used
        }
        
        // Experiment Event Handlers
        private void OnExperimentStarted(BlockStackingAvatar.Blocks.BlockStackingExperiment exp)
        {
            ShowExperiment();
            StartGuidanceUpdates();
        }
        
        private void OnExperimentCompleted(BlockStackingAvatar.Blocks.BlockStackingExperiment exp)
        {
            ShowResults();
            UpdateResultsDisplay(exp);
            ShowCompletionEffect();
            StopGuidanceUpdates();
        }
        
        private void OnExperimentFailed(BlockStackingAvatar.Blocks.BlockStackingExperiment exp)
        {
            ShowMainMenu();
            StopGuidanceUpdates();
        }
        
        private void OnScoreChanged(int score)
        {
            UpdateScoreDisplay();
        }
        
        private void OnTowerHeightChanged(int height)
        {
            UpdateTowerHeightDisplay();
            UpdateProgressDisplay();
        }
        
        private void OnTimeRemainingChanged(float timeRemaining)
        {
            UpdateTimeRemainingDisplay();
        }
        
        private void OnGuidanceModeChanged(BlockStackingAvatar.Avatar.AvatarController.GuidanceMode mode)
        {
            UpdateGuidanceText(mode);
        }
        
        private void UpdateGuidanceText(BlockStackingAvatar.Avatar.AvatarController.GuidanceMode mode)
        {
            if (guidanceText == null) return;
            
            string text = mode switch
            {
                BlockStackingAvatar.Avatar.AvatarController.GuidanceMode.Instruction => "Follow the instructions to stack blocks",
                BlockStackingAvatar.Avatar.AvatarController.GuidanceMode.Correction => "Try a different approach",
                BlockStackingAvatar.Avatar.AvatarController.GuidanceMode.Encouragement => "Great job! Keep going!",
                BlockStackingAvatar.Avatar.AvatarController.GuidanceMode.Completion => "Congratulations! Task completed!",
                _ => "Continue with the experiment"
            };
            
            guidanceText.text = text;
        }
        
        private void UpdateResultsDisplay(BlockStackingAvatar.Blocks.BlockStackingExperiment exp)
        {
            if (finalScoreText != null)
            {
                finalScoreText.text = $"Final Score: {exp.CurrentScore}";
            }
            
            if (completionTimeText != null)
            {
                float time = exp.ExperimentElapsedTime;
                int minutes = Mathf.FloorToInt(time / 60f);
                int seconds = Mathf.FloorToInt(time % 60f);
                completionTimeText.text = $"Completion Time: {minutes:00}:{seconds:00}";
            }
            
            if (blocksUsedText != null)
            {
                blocksUsedText.text = $"Blocks Used: {exp.StackedBlocks.Count}";
            }
            
            if (accuracyText != null)
            {
                float accuracy = (float)exp.CurrentTowerHeight / exp.TargetTowerHeight * 100f;
                accuracyText.text = $"Accuracy: {accuracy:F1}%";
            }
        }
        
        private void StartGuidanceUpdates()
        {
            if (guidanceUpdateCoroutine != null)
            {
                StopCoroutine(guidanceUpdateCoroutine);
            }
            
            guidanceUpdateCoroutine = StartCoroutine(GuidanceUpdateCoroutine());
        }
        
        private void StopGuidanceUpdates()
        {
            if (guidanceUpdateCoroutine != null)
            {
                StopCoroutine(guidanceUpdateCoroutine);
                guidanceUpdateCoroutine = null;
            }
        }
        
        private IEnumerator GuidanceUpdateCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(1f);
                
                if (experiment != null && experiment.IsExperimentActive)
                {
                    // Update guidance based on experiment state
                    if (experiment.HasRecentError())
                    {
                        UpdateGuidanceText(BlockStackingAvatar.Avatar.AvatarController.GuidanceMode.Correction);
                    }
                    else if (experiment.HasRecentSuccess())
                    {
                        UpdateGuidanceText(BlockStackingAvatar.Avatar.AvatarController.GuidanceMode.Encouragement);
                    }
                }
            }
        }
        
        private void ShowCompletionEffect()
        {
            if (completionEffect != null)
            {
                completionEffect.SetActive(true);
                StartCoroutine(HideEffectAfterDelay(completionEffect, 3f));
            }
        }
        
        private IEnumerator HideEffectAfterDelay(GameObject effect, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (effect != null)
            {
                effect.SetActive(false);
            }
        }
        
        private void OnDestroy()
        {
            // Clean up event listeners
            if (guidanceUpdateCoroutine != null)
            {
                StopCoroutine(guidanceUpdateCoroutine);
            }
        }
    }
}
