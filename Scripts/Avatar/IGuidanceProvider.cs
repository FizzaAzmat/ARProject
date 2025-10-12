using UnityEngine;

namespace BlockStackingAvatar.Avatar
{
    /// <summary>
    /// Interface for providing guidance to users during block stacking experiments
    /// </summary>
    public interface IGuidanceProvider
    {
        /// <summary>
        /// Gets the current guidance mode based on experiment state
        /// </summary>
        /// <returns>Current guidance mode</returns>
        AvatarController.GuidanceMode GetCurrentGuidanceMode();
        
        /// <summary>
        /// Provides guidance based on the specified mode
        /// </summary>
        /// <param name="mode">Guidance mode to provide</param>
        void ProvideGuidance(AvatarController.GuidanceMode mode);
        
        /// <summary>
        /// Gets guidance text for the current situation
        /// </summary>
        /// <returns>Guidance text to display</returns>
        string GetGuidanceText();
        
        /// <summary>
        /// Gets audio clip for guidance
        /// </summary>
        /// <returns>Audio clip to play</returns>
        AudioClip GetGuidanceAudio();
    }
}
