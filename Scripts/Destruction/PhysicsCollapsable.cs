using Godot;
using System;

public partial class PhysicsCollapsable : RigidBody3D, ICollapsable
{
	protected GameManager GameManager;
	
	[Export] protected Node3D[] StructureProbes;
	[Export] protected Node3D[] VisualProbes;
	[Export] public string Dest = "";
	[Export] public bool DoubleSided = true;
	[Export] public float Depth = 0.15f;
	[Export] public uint Layers = (1 << 1 - 1);
	[Export] public float InstaKillDistance = 0f;
	protected float NonDestructDistance = 0.2f;
	
	protected bool Dead = false;
	
	public override void _Ready()
	{
		GameManager = (GameManager)GetTree().Root.FindChild("GameManager", true, false);
		
		//EarlyCheck();
	}
	
	void ICollapsable.Tag(Vector3 At)
	{
		if (Dead) return;
		
		if (GlobalPosition.DistanceTo(At) <= InstaKillDistance) CommitDie();
		
		foreach (Node3D Probe in StructureProbes)
			if (CheckPoint(Probe)) return;
		
		//if (GlobalPosition.DistanceTo(At) <= NonDestructDistance) CommitDie();
		//else 
		CommitDestDie();
	}
	
	private bool CheckPoint(Node3D Probe)
	{
		if (DoubleSided)
			return (GameManager.Raycast(Probe.GlobalPosition, Probe.GlobalPosition - Probe.GlobalBasis.Z * Depth, Layers).DidHit || 
				GameManager.Raycast(Probe.GlobalPosition, Probe.GlobalPosition + Probe.GlobalBasis.Z * Depth, Layers).DidHit);
		
		return GameManager.Raycast(Probe.GlobalPosition, Probe.GlobalPosition - Probe.GlobalBasis.Z * Depth, Layers).DidHit;
	}
	
	private async void EarlyCheck()
	{
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		
		((ICollapsable)this).Tag(Vector3.Zero);
	}
	
	protected virtual void CommitDestDie()
	{
		if (Dest != "") GameManager.DestructionManager.QueueDestruction(GlobalPosition, Dest);
		
		CommitDie();
	}
	
	protected virtual void CommitDie()
	{
		SetFreezeEnabled(false);
		CollisionLayer = (1 << 3 - 1);
		SetAxisVelocity(new Vector3(
			GameManager.Rng.RandfRange(-1f, 1f), 
			1f, 
			GameManager.Rng.RandfRange(-1f, 1f)).Normalized() * 2f);
		ApplyTorqueImpulse(new Vector3(
			GameManager.Rng.RandfRange(-1f, 1f), 
			0f, 
			GameManager.Rng.RandfRange(-1f, 1f)) * 0.25f);
		
		Dead = true;
	}
}
