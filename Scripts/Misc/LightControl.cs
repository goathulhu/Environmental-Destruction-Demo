using Godot;
using System;

public partial class LightControl : OmniLight3D
{
	Camera3D Camera;
	
	[Export] float DistanceClose = 8f;
	[Export] float StrengthClose = 256f;
	[Export] float DistanceFar = 16f;
	[Export] float StrengthFar = 0f;
	
	[Export(PropertyHint.Layers3DPhysics)]
	uint CollisionMask = 
		(1 << 1 - 1) | 
		//(1 << 2 - 1) | 
		(1 << 3 - 1) | 
		(1 << 4 - 1) | 
		(1 << 5 - 1) | 
		(1 << 6 - 1) | 
		(1 << 7 - 1) | 
		(1 << 8 - 1) | 
		(1 << 9 - 1) | 
		(1 << 10 - 1) | 
		(1 << 11 - 1) | 
		(1 << 12 - 1) | 
		(1 << 13 - 1) | 
		(1 << 14 - 1) | 
		(1 << 15 - 1) | 
		(1 << 16 - 1) | 
		(1 << 17 - 1) | 
		(1 << 18 - 1) | 
		(1 << 19 - 1) | 
		(1 << 20 - 1) | 
		(1 << 21 - 1) | 
		(1 << 22 - 1) | 
		(1 << 23 - 1) | 
		(1 << 24 - 1);
	
	public override void _Ready()
	{
		Camera = ((GameManager)GetTree().Root.FindChild("GameManager", true, false)).Player.PlayerCamera;
	}
	
	public override void _Process(double delta)
	{
		float DeltaPos = GlobalPosition.DistanceTo(Camera.GlobalPosition);
		float Lerp = Mathf.Clamp((DeltaPos - DistanceClose) / (DistanceFar - DistanceClose), 0f, 1f);
		
		LightVolumetricFogEnergy = Mathf.Lerp(StrengthClose, StrengthFar, Lerp);
	}
}
