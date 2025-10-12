using UnityEngine;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.Utilities;
using System.Collections;

namespace BlockStackingAvatar.Blocks
{
    /// <summary>
    /// Represents a stackable block in the AR environment
    /// Handles physics, interaction, and stacking mechanics
    /// </summary>
    public class StackableBlock : MonoBehaviour, IMixedRealityPointerHandler, IMixedRealityFocusHandler
    {
        [Header("Block Properties")]
        [SerializeField] private BlockType blockType = BlockType.Small;
        [SerializeField] private BlockColor blockColor = BlockColor.Red;
        [SerializeField] private float blockMass = 1.0f;
        [SerializeField] private float blockDrag = 0.5f;
        [SerializeField] private float blockAngularDrag = 0.5f;
        
        [Header("Stacking Settings")]
        [SerializeField] private float stackingTolerance = 0.1f;
        [SerializeField] private float stackingForce = 10.0f;
        [SerializeField] private LayerMask stackableLayers = 1;
        
        [Header("Visual Feedback")]
        [SerializeField] private Material defaultMaterial;
        [SerializeField] private Material highlightMaterial;
        [SerializeField] private Material errorMaterial;
        [SerializeField] private GameObject highlightEffect;
        
        [Header("Audio")]
        [SerializeField] private AudioClip pickupSound;
        [SerializeField] private AudioClip dropSound;
        [SerializeField] private AudioClip stackSound;
        [SerializeField] private AudioClip errorSound;
        
        // Private fields
        private Rigidbody blockRigidbody;
        private Collider blockCollider;
        private Renderer blockRenderer;
        private AudioSource audioSource;
        private Vector3 originalPosition;
        private Quaternion originalRotation;
        private bool isBeingManipulated = false;
        private bool isStacked = false;
        private StackableBlock stackedOnBlock = null;
        private Coroutine highlightCoroutine;
        
        // Events
        public System.Action<StackableBlock> OnBlockPickedUp;
        public System.Action<StackableBlock> OnBlockDropped;
        public System.Action<StackableBlock, StackableBlock> OnBlockStacked;
        public System.Action<StackableBlock> OnBlockUnstacked;
        public System.Action<StackableBlock> OnBlockFocused;
        public System.Action<StackableBlock> OnBlockUnfocused;
        
        public enum BlockType
        {
            Small,
            Medium,
            Large
        }
        
        public enum BlockColor
        {
            Red,
            Blue,
            Green,
            Yellow,
            Purple,
            Orange
        }
        
        // Properties
        public BlockType Type => blockType;
        public BlockColor Color => blockColor;
        public bool IsBeingManipulated => isBeingManipulated;
        public bool IsStacked => isStacked;
        public StackableBlock StackedOnBlock => stackedOnBlock;
        public Vector3 OriginalPosition => originalPosition;
        public Quaternion OriginalRotation => originalRotation;
        
        private void Awake()
        {
            InitializeBlock();
        }
        
        private void Start()
        {
            StoreOriginalTransform();
            SetupPhysics();
            SetupVisuals();
            SetupAudio();
        }
        
        private void Update()
        {
            if (isBeingManipulated)
            {
                CheckForStacking();
            }
        }
        
        private void InitializeBlock()
        {
            // Get or add required components
            blockRigidbody = GetComponent<Rigidbody>();
            if (blockRigidbody == null)
            {
                blockRigidbody = gameObject.AddComponent<Rigidbody>();
            }
            
            blockCollider = GetComponent<Collider>();
            if (blockCollider == null)
            {
                blockCollider = gameObject.AddComponent<BoxCollider>();
            }
            
            blockRenderer = GetComponent<Renderer>();
            if (blockRenderer == null)
            {
                blockRenderer = gameObject.AddComponent<MeshRenderer>();
            }
            
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        
        private void StoreOriginalTransform()
        {
            originalPosition = transform.position;
            originalRotation = transform.rotation;
        }
        
        private void SetupPhysics()
        {
            blockRigidbody.mass = blockMass;
            blockRigidbody.drag = blockDrag;
            blockRigidbody.angularDrag = blockAngularDrag;
            blockRigidbody.useGravity = true;
            blockRigidbody.isKinematic = false;
        }
        
        private void SetupVisuals()
        {
            // Set block size based on type
            Vector3 scale = GetBlockScale();
            transform.localScale = scale;
            
            // Set block color
            if (blockRenderer != null && defaultMaterial != null)
            {
                Material blockMaterial = new Material(defaultMaterial);
                blockMaterial.color = GetBlockColor();
                blockRenderer.material = blockMaterial;
            }
            
            // Setup highlight effect
            if (highlightEffect != null)
            {
                highlightEffect.SetActive(false);
            }
        }
        
        private void SetupAudio()
        {
            if (audioSource != null)
            {
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 1.0f; // 3D sound
            }
        }
        
        private Vector3 GetBlockScale()
        {
            switch (blockType)
            {
                case BlockType.Small:
                    return Vector3.one * 0.1f;
                case BlockType.Medium:
                    return Vector3.one * 0.15f;
                case BlockType.Large:
                    return Vector3.one * 0.2f;
                default:
                    return Vector3.one * 0.1f;
            }
        }
        
        private Color GetBlockColor()
        {
            switch (blockColor)
            {
                case BlockColor.Red:
                    return Color.red;
                case BlockColor.Blue:
                    return Color.blue;
                case BlockColor.Green:
                    return Color.green;
                case BlockColor.Yellow:
                    return Color.yellow;
                case BlockColor.Purple:
                    return new Color(0.5f, 0f, 1f);
                case BlockColor.Orange:
                    return new Color(1f, 0.5f, 0f);
                default:
                    return Color.white;
            }
        }
        
        private void CheckForStacking()
        {
            // Check for nearby stackable objects
            Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, stackingTolerance, stackableLayers);
            
            foreach (Collider col in nearbyColliders)
            {
                StackableBlock otherBlock = col.GetComponent<StackableBlock>();
                if (otherBlock != null && otherBlock != this && CanStackOn(otherBlock))
                {
                    AttemptStacking(otherBlock);
                    break;
                }
            }
        }
        
        private bool CanStackOn(StackableBlock otherBlock)
        {
            // Check if this block can be stacked on the other block
            if (otherBlock.IsBeingManipulated) return false;
            
            // Check height difference
            float heightDifference = transform.position.y - otherBlock.transform.position.y;
            if (heightDifference < 0.05f || heightDifference > 0.3f) return false;
            
            // Check horizontal alignment
            Vector2 thisPos = new Vector2(transform.position.x, transform.position.z);
            Vector2 otherPos = new Vector2(otherBlock.transform.position.x, otherBlock.transform.position.z);
            float horizontalDistance = Vector2.Distance(thisPos, otherPos);
            
            return horizontalDistance < stackingTolerance;
        }
        
        private void AttemptStacking(StackableBlock targetBlock)
        {
            // Snap to stacking position
            Vector3 stackPosition = targetBlock.transform.position;
            stackPosition.y += targetBlock.transform.localScale.y + transform.localScale.y;
            
            transform.position = stackPosition;
            transform.rotation = targetBlock.transform.rotation;
            
            // Make kinematic for stable stacking
            blockRigidbody.isKinematic = true;
            
            // Update stacking state
            isStacked = true;
            stackedOnBlock = targetBlock;
            
            // Notify listeners
            OnBlockStacked?.Invoke(this, targetBlock);
            
            // Play stacking sound
            PlayAudio(stackSound);
            
            // Show success feedback
            ShowFeedback(true);
        }
        
        public void Unstack()
        {
            if (!isStacked) return;
            
            // Restore physics
            blockRigidbody.isKinematic = false;
            
            // Clear stacking state
            isStacked = false;
            StackableBlock previousStackedOn = stackedOnBlock;
            stackedOnBlock = null;
            
            // Notify listeners
            OnBlockUnstacked?.Invoke(this);
            
            // Play unstacking sound
            PlayAudio(dropSound);
        }
        
        public void ResetToOriginalPosition()
        {
            transform.position = originalPosition;
            transform.rotation = originalRotation;
            blockRigidbody.velocity = Vector3.zero;
            blockRigidbody.angularVelocity = Vector3.zero;
            blockRigidbody.isKinematic = false;
            
            isStacked = false;
            stackedOnBlock = null;
            isBeingManipulated = false;
        }
        
        private void ShowFeedback(bool isSuccess)
        {
            if (highlightCoroutine != null)
            {
                StopCoroutine(highlightCoroutine);
            }
            
            highlightCoroutine = StartCoroutine(HighlightCoroutine(isSuccess));
        }
        
        private IEnumerator HighlightCoroutine(bool isSuccess)
        {
            Material originalMaterial = blockRenderer.material;
            Material feedbackMaterial = isSuccess ? highlightMaterial : errorMaterial;
            
            if (feedbackMaterial != null)
            {
                blockRenderer.material = feedbackMaterial;
                yield return new WaitForSeconds(0.5f);
                blockRenderer.material = originalMaterial;
            }
            
            if (highlightEffect != null)
            {
                highlightEffect.SetActive(true);
                yield return new WaitForSeconds(1.0f);
                highlightEffect.SetActive(false);
            }
        }
        
        private void PlayAudio(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
        
        // IMixedRealityPointerHandler implementation
        public void OnPointerDown(MixedRealityPointerEventData eventData)
        {
            if (isStacked) return;
            
            isBeingManipulated = true;
            blockRigidbody.isKinematic = true;
            
            OnBlockPickedUp?.Invoke(this);
            PlayAudio(pickupSound);
        }
        
        public void OnPointerDragged(MixedRealityPointerEventData eventData)
        {
            if (!isBeingManipulated) return;
            
            // Update position based on pointer
            transform.position = eventData.Pointer.Result.Details.Point;
        }
        
        public void OnPointerUp(MixedRealityPointerEventData eventData)
        {
            if (!isBeingManipulated) return;
            
            isBeingManipulated = false;
            blockRigidbody.isKinematic = false;
            
            OnBlockDropped?.Invoke(this);
            PlayAudio(dropSound);
        }
        
        public void OnPointerClicked(MixedRealityPointerEventData eventData)
        {
            // Handle click events if needed
        }
        
        // IMixedRealityFocusHandler implementation
        public void OnFocusEnter(FocusEventData eventData)
        {
            OnBlockFocused?.Invoke(this);
            
            if (highlightEffect != null)
            {
                highlightEffect.SetActive(true);
            }
        }
        
        public void OnFocusExit(FocusEventData eventData)
        {
            OnBlockUnfocused?.Invoke(this);
            
            if (highlightEffect != null)
            {
                highlightEffect.SetActive(false);
            }
        }
        
        private void OnDestroy()
        {
            if (highlightCoroutine != null)
            {
                StopCoroutine(highlightCoroutine);
            }
        }
    }
}
