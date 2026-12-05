using Godot;
using System;

public partial class CollapsableGroup : Node3D
{
	[Export] public Collapsable[] Collapsables;
	[Export] public PhysicsCollapsable[] PhysicsCollapsables;
	
	public virtual void Init(Vector3 At)
	{
		GameManager GameManager = (GameManager)GetTree().Root.FindChild("GameManager", true, false);
		
		if (Collapsables != null)
			GameManager.DestructionManager.QueueCollapsable(Collapsables, At);
		if (PhysicsCollapsables != null)
			GameManager.DestructionManager.QueueCollapsable(PhysicsCollapsables, At);
	}
}
