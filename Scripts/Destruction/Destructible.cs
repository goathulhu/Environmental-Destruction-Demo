using Godot;
using System;

public partial class Destructible : CsgMesh3D
{
	public GameManager GameManager;
	
	[Export] public float DestScalMult = 1f;
	protected float BakeTime = 0f;
	
	[Export] Node[] Placeholders;
	bool Init = false;
	
	[Export] public int DebrisCount = 0;
	[Export] public PackedScene[] DebrisPrefabs;
	[Export] public Vector3 DebrisDirection = Vector3.One;
	[Export] public float DebrisDepth = 0.1f;
	
	public override void _Ready()
	{
		GameManager = (GameManager)GetTree().Root.FindChild("GameManager", true, false);
	}
	
	public override void _Process(double delta)
	{
		if (BakeTime <= 0f) return;
		
		BakeTime -= (float)delta;
		
		if (BakeTime <= 0f)
		{
			Mesh = BakeStaticMesh();
			
			var MyChildren = GetChildren();
			foreach (Node Child in MyChildren)
			{
				Child.QueueFree();
			}
		}
	}
	
	public virtual void New(Vector3 At, Vector3 Orientation, PackedScene Destruction, float ScaleMult)
	{
		Node3D NewDest = (Node3D)Destruction.Instantiate();
		AddChild(NewDest);
		NewDest.GlobalPosition = At;
		NewDest.GlobalRotation = Orientation;
		NewDest.Scale *= DestScalMult * ScaleMult;
		
		if (DebrisCount > 0)
		{
			Debrisable Debra = (Debrisable)GameManager.DestructionManager.DestructionDebrisPrefab.Instantiate();
			AddChild(Debra);
			Debra.GlobalPosition = At;
			Debra.Rotation = Vector3.Zero;
			//Debra.Momma = this;
			//GameManager.DestructionManager.QueueDebrisable(Debra);
			Debra.SMS(this);
			/*for (int I = 0; I < DebrisCount; I++)
			{
				Vector3 Goal = (
					Debra.GlobalBasis.X * GameManager.Rng.RandfRange(-1f, 1f) + 
					Debra.GlobalBasis.Y * GameManager.Rng.RandfRange(-1f, 1f)).Normalized();
				var Result = GameManager.Raycast(Debra.GlobalPosition, Debra.GlobalPosition + Goal);
				if (Result.DidHit && Result.Collider != this)
				{
					Node3D Debris;
					if (DebrisPrefabs.Length > 1)
						Debris = (Node3D)DebrisPrefabs[GameManager.Rng.RandiRange(0, DebrisPrefabs.Length - 1)].Instantiate();
					else
						Debris = (Node3D)DebrisPrefabs[0].Instantiate();
					GetParent().AddChild(Debris);
					Debris.GlobalPosition = Result.Position;
					Debris.LookAt(Debra.GlobalPosition, Debris.GlobalPosition - Debra.GlobalBasis.Z);
				}
			}*/
		}
		
		//Debra.QueueFree();
		
		BakeTime = GameManager.Rng.RandfRange(0.5f, 1f);
		
		if (Init) return;
		
		if (Placeholders != null && Placeholders.Length != 0)
		{
			foreach (Node3D Thing in Placeholders)
			{
				if (Thing is DestructionPlaceholder)
				{
					Node3D NewThing = (Node3D)((DestructionPlaceholder)Thing).Spawn(this).Instantiate();
					GetParent().AddChild(NewThing);
					NewThing.GlobalPosition = Thing.GlobalPosition;
					NewThing.GlobalRotation = Thing.GlobalRotation;
					NewThing.Scale = Thing.Scale;
					
					if (NewThing is CollapsableGroup)
						GameManager.DestructionManager.QueueCollapsable(((CollapsableGroup)NewThing).PhysicsCollapsables);
				}
				
				Thing.QueueFree();
			}
		}
		
		Init = true;
	}
}
