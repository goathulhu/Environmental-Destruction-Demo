using Godot;
using System;

public partial class WallFragmentCollapsableGroup : CollapsableGroup
{
	[Export] Node3D[] Spots;
	[Export] PackedScene[] Prefabs;
	[Export] float RandomOffset = 0.25f;
	[Export] Vector3 RandomOffsetMask = Vector3.Zero;
	
	[ExportCategory("Overrides")]
	[Export] bool DoOverrideDest = false;
	[Export] protected string OverrideDest = "";
	[Export] bool DoOverrideDoubleSided = false;
	[Export] protected bool OverrideDoubleSided = true;
	[Export] bool DoOverrideDepth = false;
	[Export] protected float OverrideDepth = 0.15f;
	[Export] bool DoOverrideLayers = false;
	[Export] protected uint OverrideLayers = (1 << 1 - 1);
	[Export] bool DoOverrideInstaKillDistance = false;
	[Export] protected float OverrideInstaKillDistance = 0f;
	
	public override void Init(Vector3 At)
	{
		GameManager GameManager = (GameManager)GetTree().Root.FindChild("GameManager", true, false);
		
		Array.Resize(ref Collapsables, Spots.Length);
		
		for (int I = 0; I < Spots.Length; I++)
		{
			Node3D NewThing = (Node3D)Prefabs[GameManager.Rng.RandiRange(0, Prefabs.Length - 1)].Instantiate();
			AddChild(NewThing);
			NewThing.Position = new Vector3(
				Spots[I].Position.X + GameManager.Rng.RandfRange(-RandomOffset, RandomOffset) * RandomOffsetMask.X, 
				Spots[I].Position.Y + GameManager.Rng.RandfRange(-RandomOffset, RandomOffset) * RandomOffsetMask.Y, 
				Spots[I].Position.Z + GameManager.Rng.RandfRange(-RandomOffset, RandomOffset) * RandomOffsetMask.Z);
			//NewThing.Position = new Vector3(
			//	GameManager.Rng.RandfRange(-1.666f, 1.666f), 
			//	GameManager.Rng.RandfRange(-1.666f, 1.666f), 
			//	Spots[I].Position.Z);
			NewThing.Rotation = new Vector3(
				Spots[I].Rotation.X, 
				Spots[I].Rotation.Y, 
				Mathf.DegToRad(GameManager.Rng.RandfRange(0f, 360f)));
			NewThing.Scale = Spots[I].Scale;
			
			switch (NewThing)
			{
				case Collapsable NewCollapsable :
					if (DoOverrideDest) NewCollapsable.Dest = OverrideDest;
					if (DoOverrideDoubleSided) NewCollapsable.DoubleSided = OverrideDoubleSided;
					if (DoOverrideDepth) NewCollapsable.Depth = OverrideDepth;
					if (DoOverrideLayers) NewCollapsable.Layers = OverrideLayers;
					if (DoOverrideInstaKillDistance) NewCollapsable.InstaKillDistance = OverrideInstaKillDistance;
					break;
				case PhysicsCollapsable NewPhysicsCollapsable :
					if (DoOverrideDest) NewPhysicsCollapsable.Dest = OverrideDest;
					if (DoOverrideDoubleSided) NewPhysicsCollapsable.DoubleSided = OverrideDoubleSided;
					if (DoOverrideDepth) NewPhysicsCollapsable.Depth = OverrideDepth;
					if (DoOverrideLayers) NewPhysicsCollapsable.Layers = OverrideLayers;
					if (DoOverrideInstaKillDistance) NewPhysicsCollapsable.InstaKillDistance = OverrideInstaKillDistance;
					break;
			}
			
			
			Collapsables[I] = (Collapsable)NewThing;
			
			Spots[I].QueueFree();
		}
		
		if (Collapsables != null)
			GameManager.DestructionManager.QueueCollapsable(Collapsables, At);
		if (PhysicsCollapsables != null)
			GameManager.DestructionManager.QueueCollapsable(PhysicsCollapsables, At);
	}
}
