using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit.Input;

namespace BlockStackingAvatar.Avatar
{
    /// <summary>
    /// Advanced guidance system that provides contextual help during block stacking
    /// Integrates with voice commands and eye tracking for dynamic guidance
    /// </summary>
    public class AvatarGuidanceSystem : MonoBehaviour, IGuidanceProvider
    {
        [Header("Guidance Configuration")]
        [SerializeField] private GuidanceMode currentMode = GuidanceMode.Instruction;
        [SerializeField] private float guidanceUpdateInterval = 2.0f;
        [SerializeField] private bool enableContextualGuidance = true;
        [SerializeField] private bool enableVoiceGuidance = true;
        
        [Header("Guidance Content")]
        [SerializeField] private List<GuidanceMessage> instructionMessages = new List<GuidanceMessage>();
        [SerializeField] private List<GuidanceMessage> correctionMessages = new List<GuidanceMessage>();
        [SerializeField] private List<GuidanceMessage> encouragementMessages = new List<GuidanceMessage>();
        [SerializeField] private List<GuidanceMessage> completionMessages = new List<GuidanceMessage>();
        
        [Header("Contextual Guidance")]
        [SerializeField] private List<ContextualGuidance> contextualGuidance = new List<ContextualGuidance>();
        
        [Header("Audio")]
        [SerializeField] private AudioSource guidanceAudioSource;
        [SerializeField] private float audioVolume = 0.8f;
        
        // Private fields
        private BlockStackingExperiment experiment;
        private AvatarController avatarController;
        private EyeTracking.EyeGazeTracker eyeGazeTracker;
        private Voice.VoiceCommandSystem voiceCommandSystem;
        private Coroutine guidanceCoroutine;
        private int currentInstructionIndex = 0;
        private int currentCorrectionIndex = 0;
        private int currentEncouragementIndex = 0;
        private float lastGuidanceTime = 0f;
        private string lastGuidanceText = "";
        
        // Events
        public System.Action<GuidanceMessage> OnGuidanceProvided;
        public System.Action<GuidanceMode> OnGuidanceModeChanged;
        
        [System.Serializable]
        public class GuidanceMessage
        {
            public string text;
            public AudioClip audioClip;
            public float duration = 3.0f;
            public bool requiresConfirmation = false;
            public GuidancePriority priority = GuidancePriority.Normal;
        }
        
        [System.Serializable]
        public class ContextualGuidance
        {
            public string context;
            public GuidanceMessage message;
            public float triggerThreshold = 0.5f;
            public bool isActive = true;
        }
        
        public enum GuidanceMode
        {
            Instruction,
            Correction,
            Encouragement,
            Completion,
            Contextual
        }
        
        public enum GuidancePriority
        {
            Low,
            Normal,
            High,
            Critical
        }
        
        private void Start()
        {
            InitializeGuidanceSystem();
            SetupGuidanceContent();
            StartGuidanceLoop();
        }
        
        private void InitializeGuidanceSystem()
        {
            // Find required components
            experiment = FindObjectOfType<BlockStackingExperiment>();
            avatarController = GetComponent<AvatarController>();
            eyeGazeTracker = FindObjectOfType<EyeTracking.EyeGazeTracker>();
            voiceCommandSystem = FindObjectOfType<Voice.VoiceCommandSystem>();
            
            // Setup audio source
            if (guidanceAudioSource == null)
            {
                guidanceAudioSource = gameObject.AddComponent<AudioSource>();
            }
            
            guidanceAudioSource.volume = audioVolume;
            guidanceAudioSource.spatialBlend = 1.0f; // 3D audio
            
            // Subscribe to events
            if (experiment != null)
            {
                experiment.OnBlockStacked += OnBlockStacked;
                experiment.OnBlockDropped += OnBlockDropped;
                experiment.OnExperimentStarted += OnExperimentStarted;
                experiment.OnExperimentCompleted += OnExperimentCompleted;
            }
            
            if (eyeGazeTracker != null)
            {
                eyeGazeTracker.OnGazeTargetChanged += OnGazeTargetChanged;
            }
            
            if (voiceCommandSystem != null)
            {
                voiceCommandSystem.OnCommandRecognized += OnVoiceCommandRecognized;
            }
        }
        
        private void SetupGuidanceContent()
        {
            // Initialize default guidance messages if empty
            if (instructionMessages.Count == 0)
            {
                instructionMessages.AddRange(new GuidanceMessage[]
                {
                    new GuidanceMessage { text = "Welcome! Let's start building a tower together.", duration = 4f, priority = GuidancePriority.High },
                    new GuidanceMessage { text = "Pick up the red block first and place it on the platform.", duration = 5f, priority = GuidancePriority.High },
                    new GuidanceMessage { text = "Now add the blue block on top of the red one.", duration = 5f, priority = GuidancePriority.High },
                    new GuidanceMessage { text = "Great! Now let's add the green block.", duration = 4f, priority = GuidancePriority.Normal },
                    new GuidanceMessage { text = "Try to make the tower as tall as possible!", duration = 4f, priority = GuidancePriority.Normal },
                    new GuidanceMessage { text = "Focus on balancing each block carefully.", duration = 4f, priority = GuidancePriority.Normal }
                });
            }
            
            if (correctionMessages.Count == 0)
            {
                correctionMessages.AddRange(new GuidanceMessage[]
                {
                    new GuidanceMessage { text = "Try placing the block more carefully.", duration = 3f, priority = GuidancePriority.High },
                    new GuidanceMessage { text = "The block needs to be balanced on top.", duration = 3f, priority = GuidancePriority.High },
                    new GuidanceMessage { text = "Let's try a different approach.", duration = 3f, priority = GuidancePriority.Normal },
                    new GuidanceMessage { text = "Make sure the block is centered.", duration = 3f, priority = GuidancePriority.Normal },
                    new GuidanceMessage { text = "Try again with a steady hand.", duration = 3f, priority = GuidancePriority.Normal }
                });
            }
            
            if (encouragementMessages.Count == 0)
            {
                encouragementMessages.AddRange(new GuidanceMessage[]
                {
                    new GuidanceMessage { text = "Excellent work!", duration = 2f, priority = GuidancePriority.Normal },
                    new GuidanceMessage { text = "You're doing great!", duration = 2f, priority = GuidancePriority.Normal },
                    new GuidanceMessage { text = "Keep it up!", duration = 2f, priority = GuidancePriority.Normal },
                    new GuidanceMessage { text = "That's the way!", duration = 2f, priority = GuidancePriority.Normal },
                    new GuidanceMessage { text = "Perfect placement!", duration = 2f, priority = GuidancePriority.Normal }
                });
            }
            
            if (completionMessages.Count == 0)
            {
                completionMessages.AddRange(new GuidanceMessage[]
                {
                    new GuidanceMessage { text = "Congratulations! You completed the task!", duration = 4f, priority = GuidancePriority.High },
                    new GuidanceMessage { text = "Amazing tower! Well done!", duration = 4f, priority = GuidancePriority.High },
                    new GuidanceMessage { text = "Perfect! You've mastered block stacking!", duration = 4f, priority = GuidancePriority.High },
                    new GuidanceMessage { text = "Excellent work! The tower looks great!", duration = 4f, priority = GuidancePriority.High }
                });
            }
            
            // Setup contextual guidance
            if (contextualGuidance.Count == 0)
            {
                contextualGuidance.AddRange(new ContextualGuidance[]
                {
                    new ContextualGuidance 
                    { 
                        context = "user_looking_at_blocks", 
                        message = new GuidanceMessage { text = "I can see you're looking at the blocks. Try picking one up!", duration = 3f },
                        triggerThreshold = 0.7f
                    },
                    new ContextualGuidance 
                    { 
                        context = "tower_unstable", 
                        message = new GuidanceMessage { text = "The tower looks unstable. Try balancing the blocks better.", duration = 4f },
                        triggerThreshold = 0.8f
                    },
                    new ContextualGuidance 
                    { 
                        context = "user_confused", 
                        message = new GuidanceMessage { text = "Need help? Say 'give guidance' and I'll help you!", duration = 4f },
                        triggerThreshold = 0.6f
                    }
                });
            }
        }
        
        private void StartGuidanceLoop()
        {
            if (guidanceCoroutine != null)
            {
                StopCoroutine(guidanceCoroutine);
            }
            
            guidanceCoroutine = StartCoroutine(GuidanceLoop());
        }
        
        private IEnumerator GuidanceLoop()
        {
            while (true)
            {
                yield return new WaitForSeconds(guidanceUpdateInterval);
                
                if (enableContextualGuidance)
                {
                    CheckContextualGuidance();
                }
                
                // Provide regular guidance based on current mode
                ProvideGuidance(currentMode);
            }
        }
        
        private void CheckContextualGuidance()
        {
            foreach (var contextual in contextualGuidance)
            {
                if (!contextual.isActive) continue;
                
                bool shouldTrigger = false;
                
                switch (contextual.context)
                {
                    case "user_looking_at_blocks":
                        shouldTrigger = IsUserLookingAtBlocks();
                        break;
                    case "tower_unstable":
                        shouldTrigger = IsTowerUnstable();
                        break;
                    case "user_confused":
                        shouldTrigger = IsUserConfused();
                        break;
                }
                
                if (shouldTrigger && Time.time - lastGuidanceTime > 5f)
                {
                    ProvideGuidanceMessage(contextual.message);
                    break; // Only provide one contextual guidance at a time
                }
            }
        }
        
        private bool IsUserLookingAtBlocks()
        {
            if (eyeGazeTracker == null) return false;
            
            var gazeTarget = eyeGazeTracker.CurrentGazeTarget;
            return gazeTarget != null && gazeTarget.GetComponent<Blocks.StackableBlock>() != null;
        }
        
        private bool IsTowerUnstable()
        {
            if (experiment == null) return false;
            
            // Check if blocks are falling or misaligned
            var stackedBlocks = experiment.StackedBlocks;
            if (stackedBlocks.Count < 2) return false;
            
            // Simple stability check - could be enhanced
            for (int i = 1; i < stackedBlocks.Count; i++)
            {
                Vector3 currentPos = stackedBlocks[i].transform.position;
                Vector3 belowPos = stackedBlocks[i-1].transform.position;
                
                float horizontalDistance = Vector2.Distance(
                    new Vector2(currentPos.x, currentPos.z),
                    new Vector2(belowPos.x, belowPos.z)
                );
                
                if (horizontalDistance > 0.1f) // Threshold for instability
                {
                    return true;
                }
            }
            
            return false;
        }
        
        private bool IsUserConfused()
        {
            // Check if user has been inactive for too long
            if (experiment == null) return false;
            
            return experiment.ExperimentElapsedTime > 30f && experiment.CurrentTowerHeight == 0;
        }
        
        // IGuidanceProvider implementation
        public AvatarController.GuidanceMode GetCurrentGuidanceMode()
        {
            if (experiment == null) return AvatarController.GuidanceMode.Instruction;
            
            if (experiment.IsExperimentComplete())
            {
                return AvatarController.GuidanceMode.Completion;
            }
            else if (experiment.HasRecentError())
            {
                return AvatarController.GuidanceMode.Correction;
            }
            else if (experiment.HasRecentSuccess())
            {
                return AvatarController.GuidanceMode.Encouragement;
            }
            else
            {
                return AvatarController.GuidanceMode.Instruction;
            }
        }
        
        public void ProvideGuidance(AvatarController.GuidanceMode mode)
        {
            GuidanceMessage message = GetGuidanceMessage(mode);
            if (message != null)
            {
                ProvideGuidanceMessage(message);
            }
        }
        
        public string GetGuidanceText()
        {
            GuidanceMessage message = GetGuidanceMessage(currentMode);
            return message?.text ?? "Continue with the experiment.";
        }
        
        public AudioClip GetGuidanceAudio()
        {
            GuidanceMessage message = GetGuidanceMessage(currentMode);
            return message?.audioClip;
        }
        
        private GuidanceMessage GetGuidanceMessage(AvatarController.GuidanceMode mode)
        {
            switch (mode)
            {
                case AvatarController.GuidanceMode.Instruction:
                    if (currentInstructionIndex < instructionMessages.Count)
                    {
                        var message = instructionMessages[currentInstructionIndex];
                        currentInstructionIndex = (currentInstructionIndex + 1) % instructionMessages.Count;
                        return message;
                    }
                    break;
                    
                case AvatarController.GuidanceMode.Correction:
                    if (currentCorrectionIndex < correctionMessages.Count)
                    {
                        var message = correctionMessages[currentCorrectionIndex];
                        currentCorrectionIndex = (currentCorrectionIndex + 1) % correctionMessages.Count;
                        return message;
                    }
                    break;
                    
                case AvatarController.GuidanceMode.Encouragement:
                    if (currentEncouragementIndex < encouragementMessages.Count)
                    {
                        var message = encouragementMessages[currentEncouragementIndex];
                        currentEncouragementIndex = (currentEncouragementIndex + 1) % encouragementMessages.Count;
                        return message;
                    }
                    break;
                    
                case AvatarController.GuidanceMode.Completion:
                    int randomIndex = Random.Range(0, completionMessages.Count);
                    return completionMessages[randomIndex];
            }
            
            return null;
        }
        
        private void ProvideGuidanceMessage(GuidanceMessage message)
        {
            if (message == null || message.text == lastGuidanceText) return;
            
            lastGuidanceText = message.text;
            lastGuidanceTime = Time.time;
            
            // Display guidance text
            Debug.Log($"Avatar Guidance: {message.text}");
            
            // Play audio if available
            if (message.audioClip != null && guidanceAudioSource != null)
            {
                guidanceAudioSource.PlayOneShot(message.audioClip);
            }
            
            // Notify listeners
            OnGuidanceProvided?.Invoke(message);
            
            // Update avatar animation based on priority
            if (avatarController != null)
            {
                switch (message.priority)
                {
                    case GuidancePriority.Critical:
                        avatarController.SetGuidanceMode(AvatarController.GuidanceMode.Correction);
                        break;
                    case GuidancePriority.High:
                        avatarController.SetGuidanceMode(AvatarController.GuidanceMode.Instruction);
                        break;
                    case GuidancePriority.Normal:
                        avatarController.SetGuidanceMode(AvatarController.GuidanceMode.Encouragement);
                        break;
                }
            }
        }
        
        // Event handlers
        private void OnBlockStacked(Blocks.StackableBlock block)
        {
            currentMode = GuidanceMode.Encouragement;
            OnGuidanceModeChanged?.Invoke(currentMode);
        }
        
        private void OnBlockDropped(Blocks.StackableBlock block)
        {
            currentMode = GuidanceMode.Correction;
            OnGuidanceModeChanged?.Invoke(currentMode);
        }
        
        private void OnExperimentStarted(Blocks.BlockStackingExperiment exp)
        {
            currentMode = GuidanceMode.Instruction;
            OnGuidanceModeChanged?.Invoke(currentMode);
            currentInstructionIndex = 0; // Reset instruction index
        }
        
        private void OnExperimentCompleted(Blocks.BlockStackingExperiment exp)
        {
            currentMode = GuidanceMode.Completion;
            OnGuidanceModeChanged?.Invoke(currentMode);
        }
        
        private void OnGazeTargetChanged(GameObject target)
        {
            // Could provide gaze-based guidance here
        }
        
        private void OnVoiceCommandRecognized(string command)
        {
            if (command.Contains("guidance") || command.Contains("help"))
            {
                ProvideGuidance(currentMode);
            }
        }
        
        // Public methods
        public void SetGuidanceMode(GuidanceMode mode)
        {
            if (currentMode != mode)
            {
                currentMode = mode;
                OnGuidanceModeChanged?.Invoke(mode);
            }
        }
        
        public void AddGuidanceMessage(GuidanceMode mode, GuidanceMessage message)
        {
            switch (mode)
            {
                case GuidanceMode.Instruction:
                    instructionMessages.Add(message);
                    break;
                case GuidanceMode.Correction:
                    correctionMessages.Add(message);
                    break;
                case GuidanceMode.Encouragement:
                    encouragementMessages.Add(message);
                    break;
                case GuidanceMode.Completion:
                    completionMessages.Add(message);
                    break;
            }
        }
        
        public void EnableContextualGuidance(bool enable)
        {
            enableContextualGuidance = enable;
        }
        
        public void EnableVoiceGuidance(bool enable)
        {
            enableVoiceGuidance = enable;
        }
        
        private void OnDestroy()
        {
            if (guidanceCoroutine != null)
            {
                StopCoroutine(guidanceCoroutine);
            }
        }
    }
}
