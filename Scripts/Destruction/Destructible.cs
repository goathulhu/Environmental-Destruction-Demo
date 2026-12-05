using Godot;
using System;

public partial class Destructible : CsgMesh3D
{
	public GameManager GameManager;
	
	[Export] public float DestScalMult = 1f;
	protected float BakeTime = 0f;
	
	[Export] Node[] Placeholders;
	bool Init = false;
	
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
					
					switch (NewThing)
					{
						case CollapsableGroup NewCollapsableGroup :
							NewCollapsableGroup.Init(At);
							break;
						/*case CollapsableGroup NewCollapsableGroup :
							if (NewCollapsableGroup.Collapsables != null)
								GameManager.DestructionManager.QueueCollapsable(NewCollapsableGroup.Collapsables);
							if (NewCollapsableGroup.PhysicsCollapsables != null)
								GameManager.DestructionManager.QueueCollapsable(NewCollapsableGroup.PhysicsCollapsables);
							break;*/
					}
				}
				
				Thing.QueueFree();
			}
		}
		
		Init = true;
	}
}
