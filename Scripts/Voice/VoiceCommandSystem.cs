using UnityEngine;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.Utilities;
using System.Collections.Generic;
using System;

namespace BlockStackingAvatar.Voice
{
    /// <summary>
    /// Voice command system for controlling avatar and experiment
    /// Integrates with HoloLens 2 speech recognition
    /// </summary>
    public class VoiceCommandSystem : MonoBehaviour, IMixedRealitySpeechHandler
    {
        [Header("Voice Settings")]
        [SerializeField] private bool enableVoiceCommands = true;
        [SerializeField] private float commandConfidenceThreshold = 0.7f;
        [SerializeField] private float commandCooldown = 1.0f;
        
        [Header("Voice Commands")]
        [SerializeField] private List<VoiceCommand> voiceCommands = new List<VoiceCommand>();
        
        [Header("Audio Feedback")]
        [SerializeField] private AudioClip commandRecognizedSound;
        [SerializeField] private AudioClip commandFailedSound;
        [SerializeField] private AudioSource audioSource;
        
        // Private fields
        private Dictionary<string, VoiceCommand> commandDictionary = new Dictionary<string, VoiceCommand>();
        private float lastCommandTime = 0f;
        private bool isListening = false;
        
        // Events
        public System.Action<string> OnCommandRecognized;
        public System.Action<string> OnCommandExecuted;
        public System.Action<string> OnCommandFailed;
        
        [System.Serializable]
        public class VoiceCommand
        {
            public string keyword;
            public string description;
            public VoiceCommandType commandType;
            public string parameter;
            public bool requiresConfirmation;
        }
        
        public enum VoiceCommandType
        {
            StartExperiment,
            StopExperiment,
            ResetExperiment,
            SwitchAvatarType,
            MoveAvatar,
            GiveGuidance,
            ShowHelp,
            ToggleEyeTracking,
            ChangeBlockColor,
            SetTowerHeight
        }
        
        private void Start()
        {
            InitializeVoiceCommands();
            SetupAudioSource();
            RegisterSpeechHandler();
        }
        
        private void InitializeVoiceCommands()
        {
            // Initialize default voice commands
            if (voiceCommands.Count == 0)
            {
                voiceCommands.AddRange(new VoiceCommand[]
                {
                    new VoiceCommand { keyword = "start experiment", commandType = VoiceCommandType.StartExperiment, description = "Start the block stacking experiment" },
                    new VoiceCommand { keyword = "stop experiment", commandType = VoiceCommandType.StopExperiment, description = "Stop the current experiment" },
                    new VoiceCommand { keyword = "reset experiment", commandType = VoiceCommandType.ResetExperiment, description = "Reset the experiment to initial state" },
                    new VoiceCommand { keyword = "switch avatar", commandType = VoiceCommandType.SwitchAvatarType, description = "Switch between static and dynamic avatar" },
                    new VoiceCommand { keyword = "move avatar", commandType = VoiceCommandType.MoveAvatar, description = "Move avatar to a new position" },
                    new VoiceCommand { keyword = "give guidance", commandType = VoiceCommandType.GiveGuidance, description = "Request guidance from avatar" },
                    new VoiceCommand { keyword = "show help", commandType = VoiceCommandType.ShowHelp, description = "Show available voice commands" },
                    new VoiceCommand { keyword = "toggle eye tracking", commandType = VoiceCommandType.ToggleEyeTracking, description = "Toggle eye tracking on/off" },
                    new VoiceCommand { keyword = "red block", commandType = VoiceCommandType.ChangeBlockColor, parameter = "red", description = "Focus on red block" },
                    new VoiceCommand { keyword = "blue block", commandType = VoiceCommandType.ChangeBlockColor, parameter = "blue", description = "Focus on blue block" },
                    new VoiceCommand { keyword = "green block", commandType = VoiceCommandType.ChangeBlockColor, parameter = "green", description = "Focus on green block" },
                    new VoiceCommand { keyword = "tower height five", commandType = VoiceCommandType.SetTowerHeight, parameter = "5", description = "Set target tower height to 5" },
                    new VoiceCommand { keyword = "tower height ten", commandType = VoiceCommandType.SetTowerHeight, parameter = "10", description = "Set target tower height to 10" }
                });
            }
            
            // Build command dictionary
            commandDictionary.Clear();
            foreach (var command in voiceCommands)
            {
                commandDictionary[command.keyword.ToLower()] = command;
            }
        }
        
        private void SetupAudioSource()
        {
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1.0f; // 3D sound
        }
        
        private void RegisterSpeechHandler()
        {
            if (CoreServices.InputSystem != null)
            {
                CoreServices.InputSystem.RegisterHandler<IMixedRealitySpeechHandler>(this);
            }
        }
        
        private void OnDestroy()
        {
            if (CoreServices.InputSystem != null)
            {
                CoreServices.InputSystem.UnregisterHandler<IMixedRealitySpeechHandler>(this);
            }
        }
        
        // IMixedRealitySpeechHandler implementation
        public void OnSpeechKeywordRecognized(SpeechEventData eventData)
        {
            if (!enableVoiceCommands) return;
            
            string recognizedText = eventData.Command.Keyword.ToLower();
            float confidence = eventData.Command.Confidence;
            
            Debug.Log($"Voice command recognized: '{recognizedText}' with confidence: {confidence}");
            
            if (confidence < commandConfidenceThreshold)
            {
                OnCommandFailed?.Invoke(recognizedText);
                PlayAudio(commandFailedSound);
                return;
            }
            
            // Check cooldown
            if (Time.time - lastCommandTime < commandCooldown)
            {
                Debug.Log("Voice command ignored due to cooldown");
                return;
            }
            
            lastCommandTime = Time.time;
            OnCommandRecognized?.Invoke(recognizedText);
            
            // Execute command
            ExecuteVoiceCommand(recognizedText);
        }
        
        private void ExecuteVoiceCommand(string commandText)
        {
            if (commandDictionary.TryGetValue(commandText, out VoiceCommand command))
            {
                bool success = ProcessCommand(command);
                
                if (success)
                {
                    OnCommandExecuted?.Invoke(commandText);
                    PlayAudio(commandRecognizedSound);
                    Debug.Log($"Voice command executed: {command.description}");
                }
                else
                {
                    OnCommandFailed?.Invoke(commandText);
                    PlayAudio(commandFailedSound);
                    Debug.Log($"Voice command failed: {command.description}");
                }
            }
            else
            {
                Debug.LogWarning($"Unknown voice command: {commandText}");
                OnCommandFailed?.Invoke(commandText);
                PlayAudio(commandFailedSound);
            }
        }
        
        private bool ProcessCommand(VoiceCommand command)
        {
            try
            {
                switch (command.commandType)
                {
                    case VoiceCommandType.StartExperiment:
                        return StartExperiment();
                        
                    case VoiceCommandType.StopExperiment:
                        return StopExperiment();
                        
                    case VoiceCommandType.ResetExperiment:
                        return ResetExperiment();
                        
                    case VoiceCommandType.SwitchAvatarType:
                        return SwitchAvatarType();
                        
                    case VoiceCommandType.MoveAvatar:
                        return MoveAvatar();
                        
                    case VoiceCommandType.GiveGuidance:
                        return GiveGuidance();
                        
                    case VoiceCommandType.ShowHelp:
                        return ShowHelp();
                        
                    case VoiceCommandType.ToggleEyeTracking:
                        return ToggleEyeTracking();
                        
                    case VoiceCommandType.ChangeBlockColor:
                        return ChangeBlockColor(command.parameter);
                        
                    case VoiceCommandType.SetTowerHeight:
                        return SetTowerHeight(command.parameter);
                        
                    default:
                        return false;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error executing voice command: {e.Message}");
                return false;
            }
        }
        
        private bool StartExperiment()
        {
            var gameManager = Managers.GameManager.Instance;
            if (gameManager != null)
            {
                gameManager.StartExperiment();
                return true;
            }
            return false;
        }
        
        private bool StopExperiment()
        {
            var gameManager = Managers.GameManager.Instance;
            if (gameManager != null)
            {
                gameManager.StopExperiment();
                return true;
            }
            return false;
        }
        
        private bool ResetExperiment()
        {
            var gameManager = Managers.GameManager.Instance;
            if (gameManager != null)
            {
                gameManager.ResetExperiment();
                return true;
            }
            return false;
        }
        
        private bool SwitchAvatarType()
        {
            var avatarController = FindObjectOfType<Avatar.AvatarController>();
            if (avatarController != null)
            {
                var currentType = avatarController.avatarType;
                var newType = currentType == Avatar.AvatarController.AvatarType.Static ?
                    Avatar.AvatarController.AvatarType.Dynamic :
                    Avatar.AvatarController.AvatarType.Static;
                
                avatarController.SwitchAvatarType(newType);
                return true;
            }
            return false;
        }
        
        private bool MoveAvatar()
        {
            var avatarController = FindObjectOfType<Avatar.AvatarController>();
            if (avatarController != null)
            {
                // Move avatar to a random position in front of user
                Camera userCamera = Camera.main;
                if (userCamera != null)
                {
                    Vector3 newPosition = userCamera.transform.position + 
                        userCamera.transform.forward * 1.5f + 
                        UnityEngine.Random.insideUnitSphere * 0.5f;
                    newPosition.y = 0; // Keep on ground level
                    
                    avatarController.transform.position = newPosition;
                    return true;
                }
            }
            return false;
        }
        
        private bool GiveGuidance()
        {
            var avatarController = FindObjectOfType<Avatar.AvatarController>();
            if (avatarController != null)
            {
                // Trigger guidance from avatar
                avatarController.SetGuidanceMode(Avatar.AvatarController.GuidanceMode.Instruction);
                return true;
            }
            return false;
        }
        
        private bool ShowHelp()
        {
            Debug.Log("Available Voice Commands:");
            foreach (var command in voiceCommands)
            {
                Debug.Log($"- '{command.keyword}': {command.description}");
            }
            return true;
        }
        
        private bool ToggleEyeTracking()
        {
            var eyeGazeTracker = FindObjectOfType<EyeTracking.EyeGazeTracker>();
            if (eyeGazeTracker != null)
            {
                eyeGazeTracker.showGazeRay = !eyeGazeTracker.showGazeRay;
                return true;
            }
            return false;
        }
        
        private bool ChangeBlockColor(string color)
        {
            var blocks = FindObjectsOfType<Blocks.StackableBlock>();
            foreach (var block in blocks)
            {
                if (block.Color.ToString().ToLower() == color.ToLower())
                {
                    // Highlight the block
                    block.ShowFeedback(true);
                    return true;
                }
            }
            return false;
        }
        
        private bool SetTowerHeight(string height)
        {
            if (int.TryParse(height, out int targetHeight))
            {
                var experiment = FindObjectOfType<Blocks.BlockStackingExperiment>();
                if (experiment != null)
                {
                    experiment.SetTargetTowerHeight(targetHeight);
                    return true;
                }
            }
            return false;
        }
        
        private void PlayAudio(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
        
        // Public methods
        public void AddVoiceCommand(VoiceCommand command)
        {
            if (!voiceCommands.Contains(command))
            {
                voiceCommands.Add(command);
                commandDictionary[command.keyword.ToLower()] = command;
            }
        }
        
        public void RemoveVoiceCommand(string keyword)
        {
            var command = voiceCommands.Find(c => c.keyword.ToLower() == keyword.ToLower());
            if (command != null)
            {
                voiceCommands.Remove(command);
                commandDictionary.Remove(keyword.ToLower());
            }
        }
        
        public void SetVoiceCommandsEnabled(bool enabled)
        {
            enableVoiceCommands = enabled;
        }
        
        public List<VoiceCommand> GetAvailableCommands()
        {
            return new List<VoiceCommand>(voiceCommands);
        }
        
        public bool IsListening()
        {
            return isListening;
        }
        
        public void SetListening(bool listening)
        {
            isListening = listening;
        }
    }
}
