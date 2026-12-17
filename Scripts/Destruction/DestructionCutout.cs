using Godot;
using System;
using System.Collections.Generic;

public partial class DestructionCutout : Node3D
{
	GameManager GameManager;
	DestructionManager DestructionManager;
	
	[Export] int SpawnDelay = 1;
	[Export] ShapeCast3D ShapeCast;
	[Export] MeshInstance3D MeshCutout;
	[Export] PackedScene[] Actuals;
	
	public override void _Ready()
	{
		GameManager = (GameManager)GetTree().Root.FindChild("GameManager", true, false);
		DestructionManager = GameManager.DestructionManager;
	}
	
	public override void _Process(double delta)
	{
		SpawnDelay--;
		if (SpawnDelay > 0) return;
		
		ShapeCast.ForceShapecastUpdate();
		if (ShapeCast.IsColliding())
		{
			int Count = ShapeCast.GetCollisionCount();
			List<Node> Hits = new();
			for (int I = 0; I < Count; I++)
				Hits.Add((Node)ShapeCast.GetCollider(I));
			
			foreach (Node Hit in Hits)
			{
				switch (Hit)
				{
					case Destructible NewDestructible :
						NewDestructible.Mesh.Mesh = MeshOp.Difference((ArrayMesh)NewDestructible.Mesh.Mesh, (ArrayMesh)MeshCutout.Mesh, NewDestructible.Mesh.GlobalTransform, MeshCutout.GlobalTransform);
						NewDestructible.Collider.Shape = NewDestructible.Mesh.Mesh.CreateTrimeshShape();
						break;
					case ICollapsable NewICollapsable :
						//((Node)NewICollapsable).QueueFree();
						break;
				}
			}
		}
		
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
