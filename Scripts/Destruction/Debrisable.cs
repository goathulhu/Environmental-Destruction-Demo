using Godot;
using System;

public partial class Debrisable : Node3D
{
	bool Did = false;
	bool DidFull = false;
	Vector3 Origin = Vector3.Zero;
	public Destructible Momma;
	
	public void SMS(Destructible NewMomma)
	{
		Momma = NewMomma;
		
		this.Reparent(Momma.GetParent());
		//Momma.GameManager.DestructionManager.QueueDebrisable(this);
	}
	
	public void Tag()
	{
		
	}
	
	//public async void Tag()
	public override void _Process(double delta)
	{
		//await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		if (!Did) { Did = true; return; }
		if (!DidFull) { DidFull = true; return; }
		
		Origin = Position;
		
		Position = Origin + Momma.DebrisDirection.Normalized() * Momma.DebrisDepth;
		Loop();
		
		Position = Origin + Momma.DebrisDirection.Normalized() * -Momma.DebrisDepth;
		Loop();
		
		Position = Origin;
		//this.Reparent(Momma.GetParent());
		//DidFull = true;
		QueueFree();
	}
	
	private void Loop()
	{
		for (int I = 0; I < Momma.DebrisCount; I++)
		{
			Vector3 Goal = (GlobalBasis.X * Momma.GameManager.Rng.RandfRange(-1f, 1f) + 
				GlobalBasis.Y * Momma.GameManager.Rng.RandfRange(-1f, 1f)).Normalized() * 2f;
			var Result = Momma.GameManager.Raycast(GlobalPosition, GlobalPosition + Goal);
			if (Result.DidHit && Result.Collider == Momma)
			{
				Node3D Debris;
				if (Momma.DebrisPrefabs.Length > 1)
					Debris = (Node3D)Momma.DebrisPrefabs[Momma.GameManager.Rng.RandiRange(0, Momma.DebrisPrefabs.Length - 1)].Instantiate();
				else
					Debris = (Node3D)Momma.DebrisPrefabs[0].Instantiate();
				Momma.GetParent().AddChild(Debris);
				Debris.GlobalPosition = Result.Position;
				Debris.LookAt(GlobalPosition, Debris.GlobalPosition - GlobalBasis.Z);
			}
		}
	}
}
