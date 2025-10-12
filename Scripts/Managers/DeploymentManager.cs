using UnityEngine;
using UnityEditor;
using System.IO;

namespace BlockStackingAvatar.Managers
{
    /// <summary>
    /// Manages deployment configuration for HoloLens 2
    /// Handles build settings and deployment preparation
    /// </summary>
    public class DeploymentManager : MonoBehaviour
    {
        [Header("Deployment Settings")]
        [SerializeField] private string packageName = "BlockStackingAvatar";
        [SerializeField] private string companyName = "YourCompany";
        [SerializeField] private string productName = "Block Stacking Avatar Guide";
        [SerializeField] private string version = "1.0.0";
        
        [Header("HoloLens 2 Configuration")]
        [SerializeField] private bool enableEyeTracking = true;
        [SerializeField] private bool enableHandTracking = true;
        [SerializeField] private bool enableVoiceCommands = true;
        [SerializeField] private bool enableSpatialMapping = true;
        
        [Header("Build Settings")]
        [SerializeField] private string buildPath = "Builds/HoloLens2";
        [SerializeField] private bool createVisualStudioSolution = true;
        [SerializeField] private bool runAfterBuild = false;
        
        // Build configuration
        private const string HOLOLENS_PLATFORM = "WSAPlayer";
        private const string HOLOLENS_ARCHITECTURE = "ARM64";
        private const string HOLOLENS_TARGET_DEVICE = "HoloLens";
        
        private void Start()
        {
            ConfigureProjectForHoloLens();
        }
        
        [ContextMenu("Configure for HoloLens 2")]
        public void ConfigureProjectForHoloLens()
        {
            Debug.Log("Configuring project for HoloLens 2 deployment...");
            
            // Set platform to UWP
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WSA, BuildTarget.WSAPlayer);
            
            // Configure WSA settings
            ConfigureWSASettings();
            
            // Configure XR settings
            ConfigureXRSettings();
            
            // Configure player settings
            ConfigurePlayerSettings();
            
            Debug.Log("HoloLens 2 configuration completed!");
        }
        
        private void ConfigureWSASettings()
        {
            EditorUserBuildSettings.wsaArchitecture = HOLOLENS_ARCHITECTURE;
            EditorUserBuildSettings.wsaTargetDeviceFamily = new[] { WSA.TargetDeviceFamily.Holographic };
            EditorUserBuildSettings.wsaBuildAndRunDeployTarget = WSA.BuildAndRunDeployTarget.LocalMachine;
            
            // Set minimum and target SDK versions
            PlayerSettings.WSA.SetMinUWPSDK(10);
            PlayerSettings.WSA.SetTargetUWPSDK(10);
            
            // Enable required capabilities
            PlayerSettings.WSA.SetCapability(PlayerSettings.WSACapability.InternetClient, true);
            PlayerSettings.WSA.SetCapability(PlayerSettings.WSACapability.Microphone, enableVoiceCommands);
            PlayerSettings.WSA.SetCapability(PlayerSettings.WSACapability.SpatialPerception, enableSpatialMapping);
            PlayerSettings.WSA.SetCapability(PlayerSettings.WSACapability.WebCam, false);
            
            Debug.Log("WSA settings configured for HoloLens 2");
        }
        
        private void ConfigureXRSettings()
        {
            // Enable XR for Windows Mixed Reality
            var xrSettings = XRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.WSA);
            if (xrSettings != null)
            {
                xrSettings.enabled = true;
                xrSettings.supportedDevices = new[] { "Windows Mixed Reality" };
            }
            
            // Configure MRTK settings
            ConfigureMRTKSettings();
            
            Debug.Log("XR settings configured for Windows Mixed Reality");
        }
        
        private void ConfigureMRTKSettings()
        {
            // These settings would typically be configured through MRTK's configuration profile
            // For now, we'll log the recommended settings
            
            Debug.Log("MRTK Configuration Recommendations:");
            Debug.Log("- Enable Eye Tracking: " + enableEyeTracking);
            Debug.Log("- Enable Hand Tracking: " + enableHandTracking);
            Debug.Log("- Enable Voice Commands: " + enableVoiceCommands);
            Debug.Log("- Enable Spatial Mapping: " + enableSpatialMapping);
        }
        
        private void ConfigurePlayerSettings()
        {
            // Basic player settings
            PlayerSettings.companyName = companyName;
            PlayerSettings.productName = productName;
            PlayerSettings.bundleVersion = version;
            
            // UWP specific settings
            PlayerSettings.WSA.packageName = packageName;
            PlayerSettings.WSA.publisher = companyName;
            
            // Graphics settings for HoloLens 2
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.graphicsJobs = false; // Disable for HoloLens 2
            PlayerSettings.gpuSkinning = false; // Disable for performance
            
            // Quality settings
            QualitySettings.SetQualityLevel(2); // Medium quality
            
            Debug.Log("Player settings configured for HoloLens 2");
        }
        
        [ContextMenu("Build for HoloLens 2")]
        public void BuildForHoloLens2()
        {
            Debug.Log("Starting HoloLens 2 build...");
            
            // Ensure build directory exists
            if (!Directory.Exists(buildPath))
            {
                Directory.CreateDirectory(buildPath);
            }
            
            // Configure build
            ConfigureProjectForHoloLens();
            
            // Set build options
            BuildPlayerOptions buildOptions = new BuildPlayerOptions();
            buildOptions.scenes = GetBuildScenes();
            buildOptions.locationPathName = buildPath;
            buildOptions.target = BuildTarget.WSAPlayer;
            buildOptions.options = BuildOptions.None;
            
            if (createVisualStudioSolution)
            {
                buildOptions.options |= BuildOptions.None; // This will create VS solution
            }
            
            // Start build
            var buildResult = BuildPipeline.BuildPlayer(buildOptions);
            
            if (buildResult.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log("HoloLens 2 build completed successfully!");
                Debug.Log("Build path: " + buildResult.summary.outputPath);
                
                if (runAfterBuild)
                {
                    Debug.Log("Deploying to HoloLens 2...");
                    DeployToHoloLens(buildResult.summary.outputPath);
                }
            }
            else
            {
                Debug.LogError("HoloLens 2 build failed!");
                Debug.LogError("Build errors: " + buildResult.summary.totalErrors);
            }
        }
        
        private string[] GetBuildScenes()
        {
            // Get all enabled scenes
            var scenes = new string[EditorBuildSettings.scenes.Length];
            for (int i = 0; i < EditorBuildSettings.scenes.Length; i++)
            {
                scenes[i] = EditorBuildSettings.scenes[i].path;
            }
            return scenes;
        }
        
        private void DeployToHoloLens(string buildPath)
        {
            Debug.Log("Deployment to HoloLens 2 would be initiated from: " + buildPath);
            Debug.Log("Use Visual Studio to deploy the generated solution to your HoloLens 2 device.");
            Debug.Log("Make sure your HoloLens 2 is connected and in Developer Mode.");
        }
        
        [ContextMenu("Validate Configuration")]
        public void ValidateConfiguration()
        {
            Debug.Log("Validating HoloLens 2 configuration...");
            
            bool isValid = true;
            
            // Check platform
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WSAPlayer)
            {
                Debug.LogError("Platform is not set to UWP (WSAPlayer)");
                isValid = false;
            }
            
            // Check architecture
            if (EditorUserBuildSettings.wsaArchitecture != HOLOLENS_ARCHITECTURE)
            {
                Debug.LogError("Architecture is not set to ARM64");
                isValid = false;
            }
            
            // Check target device
            if (!EditorUserBuildSettings.wsaTargetDeviceFamily.Contains(WSA.TargetDeviceFamily.Holographic))
            {
                Debug.LogError("Target device family does not include Holographic");
                isValid = false;
            }
            
            // Check XR settings
            var xrSettings = XRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.WSA);
            if (xrSettings == null || !xrSettings.enabled)
            {
                Debug.LogError("XR is not enabled for WSA");
                isValid = false;
            }
            
            // Check required components
            if (FindObjectOfType<GameManager>() == null)
            {
                Debug.LogError("GameManager not found in scene");
                isValid = false;
            }
            
            if (FindObjectOfType<Avatar.AvatarController>() == null)
            {
                Debug.LogError("AvatarController not found in scene");
                isValid = false;
            }
            
            if (FindObjectOfType<Blocks.BlockStackingExperiment>() == null)
            {
                Debug.LogError("BlockStackingExperiment not found in scene");
                isValid = false;
            }
            
            if (isValid)
            {
                Debug.Log("Configuration validation passed!");
            }
            else
            {
                Debug.LogError("Configuration validation failed!");
            }
        }
        
        // Public getters for external access
        public string GetPackageName() => packageName;
        public string GetCompanyName() => companyName;
        public string GetProductName() => productName;
        public string GetVersion() => version;
        public string GetBuildPath() => buildPath;
        
        public bool IsEyeTrackingEnabled() => enableEyeTracking;
        public bool IsHandTrackingEnabled() => enableHandTracking;
        public bool IsVoiceCommandsEnabled() => enableVoiceCommands;
        public bool IsSpatialMappingEnabled() => enableSpatialMapping;
    }
}
