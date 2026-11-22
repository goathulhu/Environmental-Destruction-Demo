using Godot;
using System;

public partial class DPWallBeam : DestructionPlaceholder
{
	enum Shape
	{
		Full, 
		Door, 
		Window, 
	}
	
	[Export] Shape Type;
	[Export] PackedScene[] FullBeamPrefabs;
	[Export] PackedScene[] DoorBeamPrefabs;
	[Export] PackedScene[] WindowBeamPrefabs;
	
	public override PackedScene Spawn(Destructible Dest)
	{
		switch (Type)
		{
			case Shape.Full:
				return FullBeamPrefabs[Dest.GameManager.SampleWallNoise(this.GlobalPosition, FullBeamPrefabs.Length)];
				break;
			case Shape.Door:
				return DoorBeamPrefabs[Dest.GameManager.SampleWallNoise(this.GlobalPosition, DoorBeamPrefabs.Length)];
				break;
			default:
				return null;
		}
	}
}
