using Godot;
using System;

public partial class Placeholder : Node3D
{
	[Export] int SpawnDelay = 1;
	[Export] PackedScene[] Actuals;
	
	public override void _Process(double delta)
	{
		SpawnDelay--;
		if (SpawnDelay > 0) return;
		
		if (Actuals != null && Actuals.Length != 0)
		{
			foreach (PackedScene ActualScene in Actuals)
			{
				Node3D Actual = (Node3D)ActualScene.Instantiate();
				GetParent().AddChild(Actual, true);
				Actual.GlobalPosition = GlobalPosition;
				Actual.GlobalRotation = GlobalRotation;
				Actual.Scale = Scale;
			}
		}
		
		QueueFree();
	}
}
