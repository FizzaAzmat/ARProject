using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;

namespace BlockStackingAvatar.Blocks
{
    /// <summary>
    /// Main controller for the block stacking experiment
    /// Manages experiment flow, scoring, and data collection
    /// </summary>
    public class BlockStackingExperiment : MonoBehaviour
    {
        [Header("Experiment Configuration")]
        [SerializeField] private ExperimentMode experimentMode = ExperimentMode.FreePlay;
        [SerializeField] private int targetTowerHeight = 5;
        [SerializeField] private float experimentTimeLimit = 300f; // 5 minutes
        [SerializeField] private bool enableTimeLimit = false;
        
        [Header("Block Setup")]
        [SerializeField] private List<StackableBlock> availableBlocks = new List<StackableBlock>();
        [SerializeField] private Transform blockSpawnArea;
        [SerializeField] private Vector3 blockSpawnSpacing = new Vector3(0.3f, 0f, 0.3f);
        
        [Header("Platform Setup")]
        [SerializeField] private GameObject stackingPlatform;
        [SerializeField] private Vector3 platformPosition = Vector3.zero;
        [SerializeField] private Vector3 platformSize = new Vector3(0.5f, 0.1f, 0.5f);
        
        [Header("Scoring")]
        [SerializeField] private int pointsPerBlock = 10;
        [SerializeField] private int bonusPointsForHeight = 50;
        [SerializeField] private int penaltyForDroppedBlock = -5;
        
        [Header("Audio")]
        [SerializeField] private AudioClip experimentStartSound;
        [SerializeField] private AudioClip experimentCompleteSound;
        [SerializeField] private AudioClip timeWarningSound;
        
        // Private fields
        private List<StackableBlock> spawnedBlocks = new List<StackableBlock>();
        private List<StackableBlock> stackedBlocks = new List<StackableBlock>();
        private StackableBlock currentTowerBase = null;
        private int currentScore = 0;
        private int currentTowerHeight = 0;
        private float experimentStartTime;
        private float experimentElapsedTime;
        private bool isExperimentActive = false;
        private bool hasRecentError = false;
        private bool hasRecentSuccess = false;
        private Coroutine errorResetCoroutine;
        private Coroutine successResetCoroutine;
        private Coroutine timeWarningCoroutine;
        
        // Events
        public System.Action<BlockStackingExperiment> OnExperimentStarted;
        public System.Action<BlockStackingExperiment> OnExperimentCompleted;
        public System.Action<BlockStackingExperiment> OnExperimentFailed;
        public System.Action<int> OnScoreChanged;
        public System.Action<int> OnTowerHeightChanged;
        public System.Action<float> OnTimeRemainingChanged;
        public System.Action<StackableBlock> OnBlockStacked;
        public System.Action<StackableBlock> OnBlockDropped;
        
        public enum ExperimentMode
        {
            FreePlay,
            Tutorial,
            Challenge,
            Assessment
        }
        
        // Properties
        public bool IsExperimentActive => isExperimentActive;
        public int CurrentScore => currentScore;
        public int CurrentTowerHeight => currentTowerHeight;
        public int TargetTowerHeight => targetTowerHeight;
        public float ExperimentElapsedTime => experimentElapsedTime;
        public float TimeRemaining => enableTimeLimit ? Mathf.Max(0, experimentTimeLimit - experimentElapsedTime) : float.MaxValue;
        public List<StackableBlock> StackedBlocks => new List<StackableBlock>(stackedBlocks);
        public bool HasRecentError => hasRecentError;
        public bool HasRecentSuccess => hasRecentSuccess;
        
        private void Start()
        {
            InitializeExperiment();
            SetupPlatform();
            SpawnInitialBlocks();
        }
        
        private void Update()
        {
            if (isExperimentActive)
            {
                UpdateExperimentTime();
                CheckExperimentConditions();
            }
        }
        
        private void InitializeExperiment()
        {
            // Initialize experiment state
            currentScore = 0;
            currentTowerHeight = 0;
            experimentStartTime = 0f;
            experimentElapsedTime = 0f;
            isExperimentActive = false;
            hasRecentError = false;
            hasRecentSuccess = false;
            
            // Clear lists
            spawnedBlocks.Clear();
            stackedBlocks.Clear();
            currentTowerBase = null;
        }
        
        private void SetupPlatform()
        {
            if (stackingPlatform == null)
            {
                // Create default platform
                GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
                platform.name = "StackingPlatform";
                platform.transform.position = platformPosition;
                platform.transform.localScale = platformSize;
                platform.GetComponent<Renderer>().material.color = Color.gray;
                
                // Add platform tag for identification
                platform.tag = "StackingPlatform";
                
                stackingPlatform = platform;
            }
        }
        
        private void SpawnInitialBlocks()
        {
            if (availableBlocks.Count == 0) return;
            
            Vector3 spawnPosition = blockSpawnArea != null ? 
                blockSpawnArea.position : 
                platformPosition + Vector3.right * 2f;
            
            for (int i = 0; i < availableBlocks.Count; i++)
            {
                StackableBlock blockPrefab = availableBlocks[i];
                if (blockPrefab == null) continue;
                
                Vector3 position = spawnPosition + new Vector3(
                    (i % 3) * blockSpawnSpacing.x,
                    0f,
                    (i / 3) * blockSpawnSpacing.z
                );
                
                StackableBlock spawnedBlock = Instantiate(blockPrefab, position, Quaternion.identity);
                spawnedBlock.name = $"Block_{i}_{blockPrefab.Color}_{blockPrefab.Type}";
                
                // Subscribe to block events
                spawnedBlock.OnBlockStacked += HandleBlockStacked;
                spawnedBlock.OnBlockDropped += HandleBlockDropped;
                spawnedBlock.OnBlockPickedUp += HandleBlockPickedUp;
                
                spawnedBlocks.Add(spawnedBlock);
            }
        }
        
        private void UpdateExperimentTime()
        {
            experimentElapsedTime = Time.time - experimentStartTime;
            OnTimeRemainingChanged?.Invoke(TimeRemaining);
            
            // Check for time warnings
            if (enableTimeLimit && TimeRemaining <= 30f && timeWarningCoroutine == null)
            {
                timeWarningCoroutine = StartCoroutine(TimeWarningCoroutine());
            }
        }
        
        private void CheckExperimentConditions()
        {
            // Check if experiment is complete
            if (currentTowerHeight >= targetTowerHeight)
            {
                CompleteExperiment();
                return;
            }
            
            // Check if time limit exceeded
            if (enableTimeLimit && TimeRemaining <= 0f)
            {
                FailExperiment();
                return;
            }
            
            // Check for experiment-specific conditions
            switch (experimentMode)
            {
                case ExperimentMode.Challenge:
                    CheckChallengeConditions();
                    break;
                case ExperimentMode.Assessment:
                    CheckAssessmentConditions();
                    break;
            }
        }
        
        private void CheckChallengeConditions()
        {
            // Challenge-specific conditions
            if (stackedBlocks.Count > 0 && currentTowerHeight == 0)
            {
                // Tower collapsed
                FailExperiment();
            }
        }
        
        private void CheckAssessmentConditions()
        {
            // Assessment-specific conditions
            // Could include specific block order requirements, time limits, etc.
        }
        
        private IEnumerator TimeWarningCoroutine()
        {
            while (TimeRemaining > 0f && TimeRemaining <= 30f)
            {
                PlayAudio(timeWarningSound);
                yield return new WaitForSeconds(5f);
            }
            timeWarningCoroutine = null;
        }
        
        public void StartExperiment()
        {
            if (isExperimentActive) return;
            
            isExperimentActive = true;
            experimentStartTime = Time.time;
            experimentElapsedTime = 0f;
            
            // Reset all blocks to original positions
            foreach (StackableBlock block in spawnedBlocks)
            {
                block.ResetToOriginalPosition();
            }
            
            // Clear experiment state
            stackedBlocks.Clear();
            currentTowerBase = null;
            currentTowerHeight = 0;
            currentScore = 0;
            
            OnExperimentStarted?.Invoke(this);
            PlayAudio(experimentStartSound);
            
            Debug.Log("Block Stacking Experiment Started");
        }
        
        public void CompleteExperiment()
        {
            if (!isExperimentActive) return;
            
            isExperimentActive = false;
            
            // Calculate final score
            int finalScore = CalculateFinalScore();
            currentScore = finalScore;
            
            OnExperimentCompleted?.Invoke(this);
            OnScoreChanged?.Invoke(currentScore);
            PlayAudio(experimentCompleteSound);
            
            Debug.Log($"Experiment Completed! Final Score: {finalScore}, Tower Height: {currentTowerHeight}");
        }
        
        public void FailExperiment()
        {
            if (!isExperimentActive) return;
            
            isExperimentActive = false;
            
            OnExperimentFailed?.Invoke(this);
            
            Debug.Log("Experiment Failed");
        }
        
        public void ResetExperiment()
        {
            isExperimentActive = false;
            
            // Reset all blocks
            foreach (StackableBlock block in spawnedBlocks)
            {
                block.ResetToOriginalPosition();
            }
            
            // Clear state
            stackedBlocks.Clear();
            currentTowerBase = null;
            currentTowerHeight = 0;
            currentScore = 0;
            experimentElapsedTime = 0f;
            
            // Reset flags
            hasRecentError = false;
            hasRecentSuccess = false;
            
            if (errorResetCoroutine != null)
            {
                StopCoroutine(errorResetCoroutine);
                errorResetCoroutine = null;
            }
            
            if (successResetCoroutine != null)
            {
                StopCoroutine(successResetCoroutine);
                successResetCoroutine = null;
            }
            
            if (timeWarningCoroutine != null)
            {
                StopCoroutine(timeWarningCoroutine);
                timeWarningCoroutine = null;
            }
            
            Debug.Log("Experiment Reset");
        }
        
        private int CalculateFinalScore()
        {
            int baseScore = stackedBlocks.Count * pointsPerBlock;
            int heightBonus = currentTowerHeight >= targetTowerHeight ? bonusPointsForHeight : 0;
            int droppedPenalty = (spawnedBlocks.Count - stackedBlocks.Count) * penaltyForDroppedBlock;
            
            return baseScore + heightBonus + droppedPenalty;
        }
        
        private void HandleBlockStacked(StackableBlock block)
        {
            if (!stackedBlocks.Contains(block))
            {
                stackedBlocks.Add(block);
                UpdateTowerHeight();
                UpdateScore();
                
                OnBlockStacked?.Invoke(block);
                SetRecentSuccess();
            }
        }
        
        private void HandleBlockDropped(StackableBlock block)
        {
            if (stackedBlocks.Contains(block))
            {
                stackedBlocks.Remove(block);
                UpdateTowerHeight();
                UpdateScore();
                
                OnBlockDropped?.Invoke(block);
                SetRecentError();
            }
        }
        
        private void HandleBlockPickedUp(StackableBlock block)
        {
            // Handle block pickup if needed
        }
        
        private void UpdateTowerHeight()
        {
            int newHeight = CalculateTowerHeight();
            if (newHeight != currentTowerHeight)
            {
                currentTowerHeight = newHeight;
                OnTowerHeightChanged?.Invoke(currentTowerHeight);
            }
        }
        
        private int CalculateTowerHeight()
        {
            if (stackedBlocks.Count == 0) return 0;
            
            // Find the highest block in the stack
            float maxHeight = 0f;
            foreach (StackableBlock block in stackedBlocks)
            {
                float blockTop = block.transform.position.y + block.transform.localScale.y / 2f;
                maxHeight = Mathf.Max(maxHeight, blockTop);
            }
            
            // Calculate height relative to platform
            float platformTop = stackingPlatform.transform.position.y + stackingPlatform.transform.localScale.y / 2f;
            float relativeHeight = maxHeight - platformTop;
            
            // Convert to block count (approximate)
            return Mathf.RoundToInt(relativeHeight / 0.15f); // Assuming average block height
        }
        
        private void UpdateScore()
        {
            int newScore = CalculateCurrentScore();
            if (newScore != currentScore)
            {
                currentScore = newScore;
                OnScoreChanged?.Invoke(currentScore);
            }
        }
        
        private int CalculateCurrentScore()
        {
            int baseScore = stackedBlocks.Count * pointsPerBlock;
            int heightBonus = currentTowerHeight >= targetTowerHeight ? bonusPointsForHeight : 0;
            return baseScore + heightBonus;
        }
        
        private void SetRecentError()
        {
            hasRecentError = true;
            hasRecentSuccess = false;
            
            if (errorResetCoroutine != null)
            {
                StopCoroutine(errorResetCoroutine);
            }
            
            errorResetCoroutine = StartCoroutine(ResetErrorFlagCoroutine());
        }
        
        private void SetRecentSuccess()
        {
            hasRecentSuccess = true;
            hasRecentError = false;
            
            if (successResetCoroutine != null)
            {
                StopCoroutine(successResetCoroutine);
            }
            
            successResetCoroutine = StartCoroutine(ResetSuccessFlagCoroutine());
        }
        
        private IEnumerator ResetErrorFlagCoroutine()
        {
            yield return new WaitForSeconds(2f);
            hasRecentError = false;
            errorResetCoroutine = null;
        }
        
        private IEnumerator ResetSuccessFlagCoroutine()
        {
            yield return new WaitForSeconds(2f);
            hasRecentSuccess = false;
            successResetCoroutine = null;
        }
        
        private void PlayAudio(AudioClip clip)
        {
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
        
        // Public utility methods
        public bool IsExperimentComplete()
        {
            return !isExperimentActive && currentTowerHeight >= targetTowerHeight;
        }
        
        public bool HasRecentError()
        {
            return hasRecentError;
        }
        
        public bool HasRecentSuccess()
        {
            return hasRecentSuccess;
        }
        
        public void SetExperimentMode(ExperimentMode mode)
        {
            experimentMode = mode;
        }
        
        public void SetTargetTowerHeight(int height)
        {
            targetTowerHeight = height;
        }
        
        public void SetTimeLimit(float timeLimit)
        {
            experimentTimeLimit = timeLimit;
            enableTimeLimit = timeLimit > 0f;
        }
        
        private void OnDestroy()
        {
            // Clean up coroutines
            if (errorResetCoroutine != null)
            {
                StopCoroutine(errorResetCoroutine);
            }
            
            if (successResetCoroutine != null)
            {
                StopCoroutine(successResetCoroutine);
            }
            
            if (timeWarningCoroutine != null)
            {
                StopCoroutine(timeWarningCoroutine);
            }
        }
    }
}
