# HoloLens 2 Block Stacking Avatar Guide

A Unity AR project for Microsoft HoloLens 2 featuring an embodied avatar that guides users through block stacking experiments using both static and dynamic (eye-tracking) avatar variants.

## 🎯 What This Project Does

This project creates an **Augmented Reality (AR) experience** where users wear a HoloLens 2 headset and interact with virtual blocks in their real environment. An AI avatar guides them through building towers with blocks, providing help, encouragement, and instructions. The avatar can be controlled by voice commands and responds to where you're looking.

Think of it like having a virtual teacher standing next to you, helping you build with blocks, but everything happens in augmented reality!

## ✨ Key Features

- **Augmented Reality**: Virtual blocks and avatar appear in your real world
- **Embodied Avatar**: A virtual character that guides you through the experiment
- **Block Stacking Experiment**: Interactive virtual blocks you can pick up and stack
- **Eye-Tracking Integration**: The avatar knows where you're looking
- **Voice Commands**: Control everything by speaking to the avatar
- **Advanced Guidance System**: Smart help that adapts to your needs
- **Spatial UI**: 3D interface that floats in your space
- **Real-time Feedback**: Visual and audio feedback for your actions

## 🛠️ Requirements

### Hardware
- **Microsoft HoloLens 2** (the AR headset)
- **Windows 10/11 PC** for development

### Software
- **Unity 2022.3 LTS** (game engine)
- **Microsoft Mixed Reality Toolkit (MRTK) 3.0+** (AR framework)
- **AR Foundation 5.0+** (AR functionality)
- **Visual Studio 2019/2022** (for building and deploying)

## 🏗️ How It Works

### The Big Picture
1. **You put on the HoloLens 2** and see your real world
2. **Virtual blocks appear** floating in your space
3. **An avatar appears** to guide you
4. **You pick up blocks** using hand gestures
5. **You stack blocks** to build towers
6. **The avatar helps you** with voice and visual guidance
7. **You can talk to the avatar** to control the experience

### Technical Flow
```
HoloLens 2 → Eye Tracking → Avatar Position
     ↓
Voice Commands → Avatar Behavior
     ↓
Hand Gestures → Block Manipulation
     ↓
Block Stacking → Scoring & Feedback
```

## 🎭 Avatar Types Explained

### Static Avatar
**What it is**: A virtual character that stays in one place

**How it works**:
- Appears in a fixed position in front of you
- Doesn't move around your space
- Provides general guidance and instructions
- Responds to voice commands
- Uses predefined animations and gestures

**When to use**: Good for beginners or when you want consistent guidance

**Example**: The avatar stands 2 meters in front of you and says "Pick up the red block" when you say "give guidance"

### Dynamic Avatar
**What it is**: A virtual character that moves and responds to your attention

**How it works**:
- **Eye-tracking**: Knows where you're looking and moves accordingly
- **Follows your gaze**: If you look at blocks, the avatar moves closer to them
- **Adaptive positioning**: Stays at optimal distance and angle
- **Contextual behavior**: Changes behavior based on what you're doing
- **Voice responsive**: Still responds to all voice commands

**When to use**: More immersive experience, feels like a real assistant

**Example**: You look at the red block → Avatar moves closer to it → Avatar says "Yes, that's the red block. Pick it up!"

### Key Differences

| Feature | Static Avatar | Dynamic Avatar |
|---------|---------------|----------------|
| **Position** | Fixed location | Moves based on your gaze |
| **Eye Tracking** | Not used | Actively used |
| **Immersiveness** | Basic | High |
| **Performance** | Lower CPU usage | Higher CPU usage |
| **Best For** | Beginners | Advanced users |

## 🎤 Voice Commands System

### How Voice Commands Work
1. **You speak** into the HoloLens 2 microphone
2. **Speech recognition** processes your words
3. **Command matching** finds the right action
4. **Avatar responds** with action and feedback

### Available Voice Commands

#### Experiment Control
- **"start experiment"** - Begin the block stacking challenge
- **"stop experiment"** - End the current session
- **"reset experiment"** - Start over with fresh blocks

#### Avatar Control
- **"switch avatar"** - Change between static and dynamic avatar
- **"move avatar"** - Reposition the avatar to a new location
- **"give guidance"** - Ask the avatar for help

#### Block Interaction
- **"red block"** - Focus attention on the red block
- **"blue block"** - Focus attention on the blue block
- **"green block"** - Focus attention on the green block

#### Settings
- **"toggle eye tracking"** - Turn eye tracking on/off
- **"tower height five"** - Set goal to build 5-block tower
- **"tower height ten"** - Set goal to build 10-block tower
- **"show help"** - Display all available commands

## 🧱 Block Stacking Experiment

### How the Experiment Works

#### Setup Phase
1. **Virtual platform appears** in your real space
2. **Colored blocks spawn** around the platform
3. **Avatar gives instructions** on what to do
4. **Timer starts** (if enabled)

#### Playing Phase
1. **Look at a block** to select it
2. **Use hand gestures** to pick it up
3. **Move your hand** to position the block
4. **Release gesture** to place the block
5. **Avatar provides feedback** on your placement

#### Scoring System
- **+10 points** for each successfully stacked block
- **+50 bonus** for reaching target height
- **-5 penalty** for dropping blocks
- **Time bonus** for completing quickly

### Experiment Modes

#### Free Play
- No time limit
- No specific goals
- Learn at your own pace
- Perfect for beginners

#### Tutorial
- Step-by-step guidance
- Avatar explains each action
- Practice basic movements
- Builds confidence

#### Challenge
- Time pressure
- Specific height goals
- Performance tracking
- For experienced users

#### Assessment
- Measures your skills
- Records performance data
- Provides detailed feedback
- For evaluation purposes

## 🖥️ User Interface (UI)

### Spatial UI System
The interface appears as **3D elements floating in your space**, not on a flat screen.

#### Main Menu
- **Start Experiment** button
- **Settings** button
- **Help** button
- **Avatar Type** selector

#### During Experiment
- **Score display** (floating text)
- **Time remaining** (if applicable)
- **Tower height** indicator
- **Guidance text** from avatar

#### Visual Feedback
- **Green indicators** for success
- **Red indicators** for errors
- **Progress bars** for completion
- **3D buttons** you can tap in the air

## 🚀 How to Run the Project

### For Complete Beginners

#### Step 1: Install Required Software
1. **Download Unity Hub** from unity.com
2. **Install Unity 2022.3 LTS** through Unity Hub
3. **Install Visual Studio 2019/2022** (Community edition is free)
4. **Get a HoloLens 2** device

#### Step 2: Setup the Project
1. **Clone this repository** to your computer
2. **Open Unity Hub**
3. **Click "Add"** and select the project folder
4. **Open the project** in Unity

#### Step 3: Import Required Packages
1. **Open Package Manager** (Window → Package Manager)
2. **Install AR Foundation** (search and install)
3. **Install MRTK** (Microsoft Mixed Reality Toolkit)
4. **Install XR Plugin Management**

#### Step 4: Configure for HoloLens 2
1. **Open Build Settings** (File → Build Settings)
2. **Switch Platform** to Universal Windows Platform
3. **Click "Player Settings"**
4. **Set Target Device Family** to HoloLens
5. **Enable XR** in XR Settings

#### Step 5: Build and Deploy
1. **Connect HoloLens 2** to your PC via USB
2. **Enable Developer Mode** on HoloLens 2
3. **Build the project** (File → Build)
4. **Open the generated Visual Studio solution**
5. **Deploy to HoloLens 2** (Build → Deploy Solution)

### For Developers

#### Quick Setup
```bash
# Clone the repository
git clone [repository-url]
cd hololens-block-stacking

# Open in Unity
# Import MRTK and AR Foundation packages
# Configure build settings for HoloLens 2
# Build and deploy
```

#### Project Structure
```
Assets/
├── Scripts/
│   ├── Avatar/           # Avatar behavior and guidance
│   ├── Blocks/           # Block physics and stacking
│   ├── EyeTracking/      # Eye gaze tracking
│   ├── Voice/            # Voice command system
│   ├── UI/               # 3D user interface
│   └── Managers/         # Game state management
├── Prefabs/              # Reusable game objects
├── Materials/            # Visual materials
├── Animations/           # Avatar animations
└── Scenes/               # Game scenes
```

## 🔧 Troubleshooting

### Common Issues

#### "Avatar not responding to voice commands"
- Check microphone permissions
- Ensure voice commands are enabled
- Speak clearly and wait for processing

#### "Eye tracking not working"
- Verify HoloLens 2 eye tracking is calibrated
- Check if eye tracking is enabled in settings
- Ensure good lighting conditions

#### "Blocks not appearing"
- Check if AR Foundation is properly configured
- Verify spatial mapping is enabled
- Ensure HoloLens 2 has mapped the space

#### "Build fails"
- Check Unity version (must be 2022.3 LTS)
- Verify all required packages are installed
- Ensure Visual Studio is properly configured

### Performance Tips
- **Use Static Avatar** for better performance
- **Reduce block count** if experiencing lag
- **Close other applications** on HoloLens 2
- **Ensure good lighting** for tracking

## 📊 System Architecture

### Core Components

#### GameManager
- **Purpose**: Central coordinator for all systems
- **Responsibilities**: Initialize systems, manage state, handle events
- **Key Features**: System health monitoring, performance tracking

#### AvatarController
- **Purpose**: Controls avatar behavior and positioning
- **Responsibilities**: Handle static/dynamic modes, respond to gaze, process voice commands
- **Key Features**: Smooth movement, gaze following, command execution

#### EyeGazeTracker
- **Purpose**: Tracks where the user is looking
- **Responsibilities**: Process eye tracking data, identify gaze targets, provide stability feedback
- **Key Features**: Real-time tracking, confidence scoring, target identification

#### VoiceCommandSystem
- **Purpose**: Processes and executes voice commands
- **Responsibilities**: Speech recognition, command matching, action execution
- **Key Features**: Keyword detection, confidence filtering, command cooldown

#### BlockStackingExperiment
- **Purpose**: Manages the block stacking game
- **Responsibilities**: Spawn blocks, track progress, calculate scores, manage modes
- **Key Features**: Physics simulation, scoring system, experiment modes

## 🎓 Learning Resources

### For Beginners
- **Unity Learn**: Basic Unity tutorials
- **MRTK Documentation**: Mixed Reality development
- **HoloLens 2 User Guide**: Hardware usage

### For Developers
- **AR Foundation Documentation**: AR development
- **Unity XR Documentation**: XR development
- **HoloLens 2 Development**: Advanced features

## 🤝 Contributing

### How to Contribute
1. **Fork the repository**
2. **Create a feature branch**
3. **Make your changes**
4. **Test on HoloLens 2**
5. **Submit a pull request**

### Areas for Improvement
- **More avatar animations**
- **Additional experiment modes**
- **Enhanced voice commands**
- **Better visual feedback**
- **Performance optimizations**

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🙏 Acknowledgments

- **Microsoft Mixed Reality Toolkit** team
- **Unity Technologies** for AR Foundation
- **HoloLens 2** development community
- **Open source contributors**

---

**Ready to start building with blocks in augmented reality? Put on your HoloLens 2 and let the avatar guide you!** 🚀
