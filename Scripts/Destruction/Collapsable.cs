using Godot;
using System;

public partial class Collapsable : Node3D, ICollapsable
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
			if (CheckProbe(Probe)) return;
		
		//if (GlobalPosition.DistanceTo(At) <= NonDestructDistance) CommitDie();
		//else 
		CommitDestDie();
	}
	
	private bool CheckProbe(Node3D Probe)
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
		QueueFree();
		
		Dead = true;
	}
}
