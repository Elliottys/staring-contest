using Godot;

public partial class TestEye : Node2D
{
	BeamEyeTrackerInputDevice beam;
	public override void _Ready()
	{
		beam = GetNode<BeamEyeTrackerInputDevice>("../BeamEyeTrackerInputDevice");
		
	}
	
	public override void _Process(double delta)
	{
		QueueRedraw();
	}
	
	public override void _Draw()
	{
		Vector2 gaze = beam.ViewportGaze;
		Vector2 location = gaze * GetViewportRect().Size;

		DrawCircle(location, 15.0f, Colors.Red);
	}
}
