using Godot;
using System;

public partial class Destructible : Node3D
{
	public GameManager GameManager;
	
	[Export] public float DestScalMult = 1f;
	
	[Export] public MeshInstance3D Mesh;
	[Export] public CollisionShape3D Collider;
	
	[Export] Node[] Placeholders;
	public bool Init = false;
	
	public override void _Ready()
	{
		GameManager = (GameManager)GetTree().Root.FindChild("GameManager", true, false);
		
		Collider.Shape = Mesh.Mesh.CreateTrimeshShape();
	}
	
	public virtual void Initiate(Vector3 At)
	{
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
					}
				}
				
				Thing.QueueFree();
			}
		}
		
		Init = true;
	}
}
