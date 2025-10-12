using UnityEngine;
using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;
using System.Collections;

namespace BlockStackingAvatar.Managers
{
    /// <summary>
    /// Main game manager that coordinates all systems
    /// Handles initialization, state management, and system integration
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("System References")]
        [SerializeField] private BlockStackingAvatar.Blocks.BlockStackingExperiment experiment;
        [SerializeField] private BlockStackingAvatar.Avatar.AvatarController avatarController;
        [SerializeField] private BlockStackingAvatar.EyeTracking.EyeGazeTracker eyeGazeTracker;
        [SerializeField] private BlockStackingAvatar.UI.ExperimentUI experimentUI;
        
        [Header("Game Settings")]
        [SerializeField] private bool autoInitializeOnStart = true;
        [SerializeField] private bool enableDebugLogging = true;
        [SerializeField] private float systemCheckInterval = 1f;
        
        [Header("Performance Settings")]
        [SerializeField] private int targetFrameRate = 60;
        [SerializeField] private bool enableVSync = true;
        [SerializeField] private float physicsTimeStep = 0.02f;
        
        // Private fields
        private bool isInitialized = false;
        private bool isSystemsReady = false;
        private Coroutine systemCheckCoroutine;
        private Coroutine initializationCoroutine;
        
        // Events
        public System.Action OnGameInitialized;
        public System.Action OnSystemsReady;
        public System.Action OnGameStarted;
        public System.Action OnGameEnded;
        
        // Singleton pattern
        public static GameManager Instance { get; private set; }
        
        // Properties
        public bool IsInitialized => isInitialized;
        public bool IsSystemsReady => isSystemsReady;
        public bool IsGameActive => experiment != null && experiment.IsExperimentActive;
        
        private void Awake()
        {
            // Singleton setup
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        
        private void Start()
        {
            if (autoInitializeOnStart)
            {
                InitializeGame();
            }
        }
        
        private void Update()
        {
            if (isInitialized && isSystemsReady)
            {
                UpdateGameState();
            }
        }
        
        public void InitializeGame()
        {
            if (isInitialized) return;
            
            if (initializationCoroutine != null)
            {
                StopCoroutine(initializationCoroutine);
            }
            
            initializationCoroutine = StartCoroutine(InitializeGameCoroutine());
        }
        
        private IEnumerator InitializeGameCoroutine()
        {
            LogDebug("Starting game initialization...");
            
            // Step 1: Setup performance settings
            SetupPerformanceSettings();
            yield return new WaitForEndOfFrame();
            
            // Step 2: Find and validate required components
            FindRequiredComponents();
            yield return new WaitForEndOfFrame();
            
            // Step 3: Initialize MRTK systems
            InitializeMRTKSystems();
            yield return new WaitForEndOfFrame();
            
            // Step 4: Setup system connections
            SetupSystemConnections();
            yield return new WaitForEndOfFrame();
            
            // Step 5: Start system monitoring
            StartSystemMonitoring();
            yield return new WaitForEndOfFrame();
            
            isInitialized = true;
            OnGameInitialized?.Invoke();
            
            LogDebug("Game initialization completed successfully!");
            
            initializationCoroutine = null;
        }
        
        private void SetupPerformanceSettings()
        {
            // Set target frame rate
            Application.targetFrameRate = targetFrameRate;
            
            // Configure VSync
            QualitySettings.vSyncCount = enableVSync ? 1 : 0;
            
            // Set physics time step
            Time.fixedDeltaTime = physicsTimeStep;
            
            // Configure quality settings for HoloLens 2
            QualitySettings.SetQualityLevel(2); // Medium quality for better performance
            
            LogDebug("Performance settings configured");
        }
        
        private void FindRequiredComponents()
        {
            // Find experiment system
            if (experiment == null)
            {
                experiment = FindObjectOfType<BlockStackingAvatar.Blocks.BlockStackingExperiment>();
            }
            
            // Find avatar controller
            if (avatarController == null)
            {
                avatarController = FindObjectOfType<BlockStackingAvatar.Avatar.AvatarController>();
            }
            
            // Find eye gaze tracker
            if (eyeGazeTracker == null)
            {
                eyeGazeTracker = FindObjectOfType<BlockStackingAvatar.EyeTracking.EyeGazeTracker>();
            }
            
            // Find UI system
            if (experimentUI == null)
            {
                experimentUI = FindObjectOfType<BlockStackingAvatar.UI.ExperimentUI>();
            }
            
            // Validate required components
            if (experiment == null)
            {
                LogError("BlockStackingExperiment component not found!");
            }
            
            if (avatarController == null)
            {
                LogError("AvatarController component not found!");
            }
            
            if (eyeGazeTracker == null)
            {
                LogError("EyeGazeTracker component not found!");
            }
            
            if (experimentUI == null)
            {
                LogError("ExperimentUI component not found!");
            }
            
            LogDebug("Component discovery completed");
        }
        
        private void InitializeMRTKSystems()
        {
            // Ensure MRTK is properly initialized
            if (CoreServices.InputSystem == null)
            {
                LogError("MRTK Input System not initialized!");
                return;
            }
            
            // Configure eye tracking
            if (CoreServices.InputSystem.EyeGazeProvider != null)
            {
                LogDebug("Eye tracking system available");
            }
            else
            {
                LogWarning("Eye tracking system not available - using head gaze fallback");
            }
            
            // Configure hand tracking
            if (CoreServices.InputSystem.GazeProvider != null)
            {
                LogDebug("Hand tracking system available");
            }
            
            LogDebug("MRTK systems initialized");
        }
        
        private void SetupSystemConnections()
        {
            // Connect experiment events
            if (experiment != null)
            {
                experiment.OnExperimentStarted += OnExperimentStarted;
                experiment.OnExperimentCompleted += OnExperimentCompleted;
                experiment.OnExperimentFailed += OnExperimentFailed;
            }
            
            // Connect avatar events
            if (avatarController != null)
            {
                avatarController.OnGuidanceModeChanged += OnAvatarGuidanceModeChanged;
                avatarController.OnGazeStateChanged += OnAvatarGazeStateChanged;
            }
            
            // Connect eye tracking events
            if (eyeGazeTracker != null)
            {
                eyeGazeTracker.OnGazeTargetChanged += OnGazeTargetChanged;
                eyeGazeTracker.OnGazeStabilityChanged += OnGazeStabilityChanged;
            }
            
            // Connect UI events
            if (experimentUI != null)
            {
                experimentUI.OnExperimentStartRequested += StartExperiment;
                experimentUI.OnExperimentResetRequested += ResetExperiment;
                experimentUI.OnExperimentPauseRequested += PauseExperiment;
                experimentUI.OnExperimentStopRequested += StopExperiment;
                experimentUI.OnAvatarTypeChangeRequested += ChangeAvatarType;
            }
            
            LogDebug("System connections established");
        }
        
        private void StartSystemMonitoring()
        {
            if (systemCheckCoroutine != null)
            {
                StopCoroutine(systemCheckCoroutine);
            }
            
            systemCheckCoroutine = StartCoroutine(SystemCheckCoroutine());
            LogDebug("System monitoring started");
        }
        
        private IEnumerator SystemCheckCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(systemCheckInterval);
                
                CheckSystemHealth();
            }
        }
        
        private void CheckSystemHealth()
        {
            bool allSystemsHealthy = true;
            
            // Check experiment system
            if (experiment == null)
            {
                LogError("Experiment system is null!");
                allSystemsHealthy = false;
            }
            
            // Check avatar system
            if (avatarController == null)
            {
                LogError("Avatar system is null!");
                allSystemsHealthy = false;
            }
            
            // Check eye tracking system
            if (eyeGazeTracker == null)
            {
                LogError("Eye tracking system is null!");
                allSystemsHealthy = false;
            }
            
            // Check UI system
            if (experimentUI == null)
            {
                LogError("UI system is null!");
                allSystemsHealthy = false;
            }
            
            // Check MRTK systems
            if (CoreServices.InputSystem == null)
            {
                LogError("MRTK Input System is null!");
                allSystemsHealthy = false;
            }
            
            // Update systems ready state
            if (allSystemsHealthy && !isSystemsReady)
            {
                isSystemsReady = true;
                OnSystemsReady?.Invoke();
                LogDebug("All systems are ready!");
            }
            else if (!allSystemsHealthy && isSystemsReady)
            {
                isSystemsReady = false;
                LogWarning("Some systems are not healthy!");
            }
        }
        
        private void UpdateGameState()
        {
            // Update game state based on current systems
            if (IsGameActive)
            {
                // Game is active - monitor performance and state
                MonitorGamePerformance();
            }
        }
        
        private void MonitorGamePerformance()
        {
            // Monitor frame rate
            float currentFPS = 1f / Time.deltaTime;
            if (currentFPS < targetFrameRate * 0.8f)
            {
                LogWarning($"Performance warning: FPS is {currentFPS:F1} (target: {targetFrameRate})");
            }
            
            // Monitor memory usage
            long memoryUsage = System.GC.GetTotalMemory(false);
            if (memoryUsage > 100 * 1024 * 1024) // 100MB
            {
                LogWarning($"Memory usage is high: {memoryUsage / (1024 * 1024)}MB");
            }
        }
        
        // Public methods for game control
        public void StartExperiment()
        {
            if (!isSystemsReady)
            {
                LogError("Cannot start experiment - systems not ready!");
                return;
            }
            
            if (experiment != null)
            {
                experiment.StartExperiment();
                OnGameStarted?.Invoke();
                LogDebug("Experiment started");
            }
        }
        
        public void ResetExperiment()
        {
            if (experiment != null)
            {
                experiment.ResetExperiment();
                LogDebug("Experiment reset");
            }
        }
        
        public void PauseExperiment()
        {
            if (experiment != null && experiment.IsExperimentActive)
            {
                // Implement pause functionality
                Time.timeScale = Time.timeScale == 0f ? 1f : 0f;
                LogDebug("Experiment paused/resumed");
            }
        }
        
        public void StopExperiment()
        {
            if (experiment != null)
            {
                experiment.ResetExperiment();
                OnGameEnded?.Invoke();
                LogDebug("Experiment stopped");
            }
        }
        
        public void ChangeAvatarType(BlockStackingAvatar.Avatar.AvatarController.AvatarType newType)
        {
            if (avatarController != null)
            {
                avatarController.SwitchAvatarType(newType);
                LogDebug($"Avatar type changed to: {newType}");
            }
        }
        
        // Event handlers
        private void OnExperimentStarted(BlockStackingAvatar.Blocks.BlockStackingExperiment exp)
        {
            LogDebug("Experiment started event received");
        }
        
        private void OnExperimentCompleted(BlockStackingAvatar.Blocks.BlockStackingExperiment exp)
        {
            LogDebug($"Experiment completed with score: {exp.CurrentScore}");
            OnGameEnded?.Invoke();
        }
        
        private void OnExperimentFailed(BlockStackingAvatar.Blocks.BlockStackingExperiment exp)
        {
            LogDebug("Experiment failed");
            OnGameEnded?.Invoke();
        }
        
        private void OnAvatarGuidanceModeChanged(BlockStackingAvatar.Avatar.AvatarController.GuidanceMode mode)
        {
            LogDebug($"Avatar guidance mode changed to: {mode}");
        }
        
        private void OnAvatarGazeStateChanged(bool isGazing)
        {
            LogDebug($"Avatar gaze state changed: {isGazing}");
        }
        
        private void OnGazeTargetChanged(GameObject target)
        {
            if (target != null)
            {
                LogDebug($"Gaze target changed to: {target.name}");
            }
        }
        
        private void OnGazeStabilityChanged(bool isStable)
        {
            LogDebug($"Gaze stability changed: {isStable}");
        }
        
        // Utility methods
        private void LogDebug(string message)
        {
            if (enableDebugLogging)
            {
                Debug.Log($"[GameManager] {message}");
            }
        }
        
        private void LogWarning(string message)
        {
            Debug.LogWarning($"[GameManager] {message}");
        }
        
        private void LogError(string message)
        {
            Debug.LogError($"[GameManager] {message}");
        }
        
        // Cleanup
        private void OnDestroy()
        {
            // Stop coroutines
            if (systemCheckCoroutine != null)
            {
                StopCoroutine(systemCheckCoroutine);
            }
            
            if (initializationCoroutine != null)
            {
                StopCoroutine(initializationCoroutine);
            }
            
            // Reset time scale
            Time.timeScale = 1f;
            
            // Clear singleton reference
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        // Public getters for external access
        public BlockStackingAvatar.Blocks.BlockStackingExperiment GetExperiment() => experiment;
        public BlockStackingAvatar.Avatar.AvatarController GetAvatarController() => avatarController;
        public BlockStackingAvatar.EyeTracking.EyeGazeTracker GetEyeGazeTracker() => eyeGazeTracker;
        public BlockStackingAvatar.UI.ExperimentUI GetExperimentUI() => experimentUI;
    }
}
