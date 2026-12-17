using Godot;
using System;

public partial class QualityManager : Node
{
	GameManager GameManager;
	InputManager InputManager;
	WorldEnvironment Env;
	
	[Export] Node3D[] HighQuals;
	[Export] Node3D[] LowQuals;
	
	bool LowQuality = false;
	
	public override void _Ready()
	{
		GameManager = (GameManager)GetTree().Root.FindChild("GameManager", true, false);
		InputManager = GameManager.InputManager;
		Env = (WorldEnvironment)GetTree().Root.FindChild("WorldEnvironment", true, false);
	}

	public override void _Process(double delta)
	{
		if (!GameManager.IsConsoleOpen() && InputManager.Down("switchqualitymode"))
		{
			if (LowQuality)
			{
				foreach (Node3D Thing in HighQuals)
					Thing.Visible = true;
				
				foreach (Node3D Thing in LowQuals)
					Thing.Visible = false;
				
				Env.Environment.SsaoEnabled = true;
				Env.Environment.VolumetricFogEnabled = true;
				Env.Environment.AmbientLightSource = Godot.Environment.AmbientSource.Disabled;
				LowQuality = false;
			}
			else
			{
				foreach (Node3D Thing in HighQuals)
					Thing.Visible = false;
				
				foreach (Node3D Thing in LowQuals)
					Thing.Visible = true;
				
				Env.Environment.SsaoEnabled = false;
				Env.Environment.VolumetricFogEnabled = false;
				Env.Environment.AmbientLightSource = Godot.Environment.AmbientSource.Color;
				LowQuality = true;
			}
		}
	}
}
