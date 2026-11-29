using Godot;
using System;

public partial class Placeholder : Node3D
{
	private float DeltaTime;
	
	private float SpawnDelayTimer = 0f;
	[Export] private float SpawnDelay = 0.001f;
	
	[Export] PackedScene[] Actuals;
	
	public override void _Process(double delta)
	{
		DeltaTime = (float)delta;
		
		SpawnDelayTimer += DeltaTime;
		if (SpawnDelayTimer >= SpawnDelay) Swap();
	}
	
	private void Swap()
	{
		foreach (PackedScene ActualScene in Actuals)
		{
			Node3D Actual = (Node3D)ActualScene.Instantiate();
			GetParent().AddChild(Actual, true);
			Actual.GlobalPosition = GlobalPosition;
			Actual.GlobalRotation = GlobalRotation;
			Actual.Scale = Scale;
		}
		
		QueueFree();
	}
}
