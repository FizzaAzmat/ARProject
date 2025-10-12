using UnityEngine;
using System.Collections.Generic;

namespace BlockStackingAvatar.Avatar
{
    /// <summary>
    /// Default implementation of guidance provider for block stacking experiments
    /// </summary>
    public class DefaultGuidanceProvider : MonoBehaviour, IGuidanceProvider
    {
        [Header("Guidance Audio Clips")]
        [SerializeField] private AudioClip instructionClip;
        [SerializeField] private AudioClip correctionClip;
        [SerializeField] private AudioClip encouragementClip;
        [SerializeField] private AudioClip completionClip;
        
        [Header("Guidance Text")]
        [SerializeField] private List<string> instructionTexts = new List<string>();
        [SerializeField] private List<string> correctionTexts = new List<string>();
        [SerializeField] private List<string> encouragementTexts = new List<string>();
        [SerializeField] private List<string> completionTexts = new List<string>();
        
        private BlockStackingExperiment experiment;
        private int currentInstructionIndex = 0;
        private int currentCorrectionIndex = 0;
        private int currentEncouragementIndex = 0;
        
        private void Start()
        {
            experiment = FindObjectOfType<BlockStackingExperiment>();
            InitializeGuidanceTexts();
        }
        
        private void InitializeGuidanceTexts()
        {
            if (instructionTexts.Count == 0)
            {
                instructionTexts.AddRange(new string[]
                {
                    "Welcome! Let's start stacking blocks together.",
                    "Pick up the red block and place it on the platform.",
                    "Now add the blue block on top of the red one.",
                    "Great! Now let's add the green block.",
                    "Try to make the tower as tall as possible!"
                });
            }
            
            if (correctionTexts.Count == 0)
            {
                correctionTexts.AddRange(new string[]
                {
                    "Try placing the block more carefully.",
                    "The block needs to be balanced on top.",
                    "Let's try a different approach.",
                    "Make sure the block is centered.",
                    "Try again with a steady hand."
                });
            }
            
            if (encouragementTexts.Count == 0)
            {
                encouragementTexts.AddRange(new string[]
                {
                    "Excellent work!",
                    "You're doing great!",
                    "Keep it up!",
                    "That's the way!",
                    "Perfect placement!"
                });
            }
            
            if (completionTexts.Count == 0)
            {
                completionTexts.AddRange(new string[]
                {
                    "Congratulations! You completed the task!",
                    "Amazing tower! Well done!",
                    "Perfect! You've mastered block stacking!",
                    "Excellent work! The tower looks great!",
                    "Outstanding! You're a natural at this!"
                });
            }
        }
        
        public AvatarController.GuidanceMode GetCurrentGuidanceMode()
        {
            if (experiment == null) return AvatarController.GuidanceMode.Instruction;
            
            // Determine guidance mode based on experiment state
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
            string guidanceText = GetGuidanceText();
            AudioClip guidanceAudio = GetGuidanceAudio();
            
            // Display guidance text (could be sent to UI system)
            Debug.Log($"Avatar Guidance ({mode}): {guidanceText}");
            
            // Play audio through avatar
            AvatarController avatarController = GetComponent<AvatarController>();
            if (avatarController != null)
            {
                avatarController.PlayGuidanceAudio(guidanceAudio);
            }
        }
        
        public string GetGuidanceText()
        {
            AvatarController.GuidanceMode mode = GetCurrentGuidanceMode();
            
            switch (mode)
            {
                case AvatarController.GuidanceMode.Instruction:
                    if (currentInstructionIndex < instructionTexts.Count)
                    {
                        string text = instructionTexts[currentInstructionIndex];
                        currentInstructionIndex = (currentInstructionIndex + 1) % instructionTexts.Count;
                        return text;
                    }
                    break;
                    
                case AvatarController.GuidanceMode.Correction:
                    if (currentCorrectionIndex < correctionTexts.Count)
                    {
                        string text = correctionTexts[currentCorrectionIndex];
                        currentCorrectionIndex = (currentCorrectionIndex + 1) % correctionTexts.Count;
                        return text;
                    }
                    break;
                    
                case AvatarController.GuidanceMode.Encouragement:
                    if (currentEncouragementIndex < encouragementTexts.Count)
                    {
                        string text = encouragementTexts[currentEncouragementIndex];
                        currentEncouragementIndex = (currentEncouragementIndex + 1) % encouragementTexts.Count;
                        return text;
                    }
                    break;
                    
                case AvatarController.GuidanceMode.Completion:
                    int randomIndex = Random.Range(0, completionTexts.Count);
                    return completionTexts[randomIndex];
            }
            
            return "Let's continue with the experiment.";
        }
        
        public AudioClip GetGuidanceAudio()
        {
            AvatarController.GuidanceMode mode = GetCurrentGuidanceMode();
            
            switch (mode)
            {
                case AvatarController.GuidanceMode.Instruction:
                    return instructionClip;
                case AvatarController.GuidanceMode.Correction:
                    return correctionClip;
                case AvatarController.GuidanceMode.Encouragement:
                    return encouragementClip;
                case AvatarController.GuidanceMode.Completion:
                    return completionClip;
                default:
                    return instructionClip;
            }
        }
        
        public void ResetGuidanceIndices()
        {
            currentInstructionIndex = 0;
            currentCorrectionIndex = 0;
            currentEncouragementIndex = 0;
        }
        
        public void AddCustomGuidanceText(AvatarController.GuidanceMode mode, string text)
        {
            switch (mode)
            {
                case AvatarController.GuidanceMode.Instruction:
                    instructionTexts.Add(text);
                    break;
                case AvatarController.GuidanceMode.Correction:
                    correctionTexts.Add(text);
                    break;
                case AvatarController.GuidanceMode.Encouragement:
                    encouragementTexts.Add(text);
                    break;
                case AvatarController.GuidanceMode.Completion:
                    completionTexts.Add(text);
                    break;
            }
        }
    }
}
