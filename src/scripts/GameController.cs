using Godot;
using System;

public partial class GameController : Node
{
	[Export]
	private Vector2 minRegion;
	[Export]
	private Vector2 maxRegion;
	
	private Vector2 screen = new Vector2(320, 240);
	
	private double score;
	
	RichTextLabel textObject;
	BeamEyeTrackerInputDevice beam;
	
	public override void _Ready()
	{
		textObject = GetNode<RichTextLabel>("RichTextLabel");
		beam = GetNode<BeamEyeTrackerInputDevice>("../BeamEyeTrackerInputDevice");
		score = 5.0f;
	}
	
	public override void _Process(double delta)
	{
		Vector2 gaze = beam.ViewportGaze;
		Vector2 location = gaze * screen;
		
		if (location.X > minRegion.X && location.X < maxRegion.X
		&& location.Y > minRegion.Y && location.Y < maxRegion.Y)
		{
			score += delta;
		}
		else
		{
			score -= delta;
		}
		
		if (score > 5)
		{
			score = 5;
		}
		if (score < 0)
		{
			GetTree().ChangeSceneToFile("res://states/menu.tscn");
		}
		
		textObject.Text = Math.Floor(score).ToString();
	}
}
