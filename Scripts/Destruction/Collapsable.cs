using Godot;
using System;

public partial class Collapsable : Node3D, ICollapsable
{
	protected GameManager GameManager;
	
	[Export] protected Node3D[] StructureProbes;
	[Export] protected Node3D[] VisualProbes;
	[Export] protected string Dest = "";
	[Export] protected bool DoubleSided = true;
	[Export] protected float Depth = 0.15f;
	[Export] protected uint Layers = (1 << 1 - 1);
	
	protected bool Dead = false;
	
	public override void _Ready()
	{
		GameManager = (GameManager)GetTree().Root.FindChild("GameManager", true, false);
		
		//EarlyCheck();
	}
	
	void ICollapsable.Tag()
	{
		if (Dead) return;
		
		foreach (Node3D Probe in StructureProbes)
			if (CheckProbe(Probe)) return;
		
		if (Dest != "") GameManager.DestructionManager.QueueDestruction(GlobalPosition, Dest);
		
		CommitDie();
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
		
		foreach (Node3D Probe in StructureProbes)
		{
			if (CheckProbe(Probe)) return;
		}
		
		QueueFree();
	}
	
	protected virtual void CommitDie()
	{
		QueueFree();
		
		Dead = true;
	}
}
