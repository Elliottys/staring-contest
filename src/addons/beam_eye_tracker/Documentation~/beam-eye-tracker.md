# Beam Eye Tracker Plugin for Godot

Godot C# integration for the Beam Eye Tracker SDK (Beta).

## Requirements

- Godot 4.0 or later with C# support
- Windows 10 or newer
- Beam Eye Tracker application installed and configured

The SDK archive currently includes the Windows Godot plugin and the Windows
native SDK client library under `bin/x86_64`.

## Installation

1. Copy `godot/addons/beam_eye_tracker` into your Godot project's `addons/` directory.
2. Enable the plugin from `Project > Project Settings > Plugins`.
3. Add a `BeamEyeTrackerInputDevice` node where your game needs tracking data.

## Available Data

`BeamEyeTrackerInputDevice` exposes Godot-compatible signals for:

- tracking status
- head pose
- gaze
- smoothed sim game camera position and rotation
- foveated rendering state

Camera control uses the SDK 2.2 sim game camera convention. The node samples the
smoothed sim game camera state once per Godot frame and exposes camera rotation
as a Godot `Basis` for direct camera control.
`IsCameraPoseValid` and `CameraPoseValidityChanged` distinguish tracking reception
from availability of a valid smoothed camera pose. The bundled
`CameraControlBehaviour.cs` resets its controlled camera pose to identity once
when a previously valid camera pose becomes invalid. A developer can decide
whether to apply this reset or return controls to mouse and keyboard in a custom
behaviour.

## Full Documentation

Find the complete Beam Eye Tracker SDK documentation at https://docs.beam.eyeware.tech/
