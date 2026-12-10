using Godot;
using System;
using System.Collections.Generic;

public partial class DestructionManager : Node
{
	GameManager GameManager;
	Console Console;
	ProjectileManager ProjectileManager;
	
	Dictionary<string, ArrayMesh> Destructions = new();
	
	private (ICollapsable Coll, Vector3 At)[] CollapsableQueue = new (ICollapsable Coll, Vector3 At)[512];
	//private Collapsable[] CollapsableQueue = new Collapsable[64];
	private bool HasQueuedCollapsables = false;
	private int CurrentCollapsables = 0;
	
	private (Vector3 At, string Type, float ScaleMult)[] DestructibleQueue = new (Vector3 At, string Type, float ScaleMult)[512];
	private bool HasQueuedDestructions = false;
	private int CurrentDestructions = 0;
	
	[Export] private Node3D Get;
	
	public override void _Ready()
	{
		GameManager = (GameManager)GetTree().Root.FindChild("GameManager", true, false);
		Console = (Console)GetTree().Root.FindChild("Console", true, false);
		ProjectileManager = (ProjectileManager)GetTree().Root.FindChild("ProjectileManager", true, false);
		
		foreach (Node Child in GetChildren())
		{
			if (Child is MeshInstance3D)
			{
				Destructions.Add(((MeshInstance3D)Child).Name, (ArrayMesh)((MeshInstance3D)Child).Mesh);
				Child.QueueFree();
			}
		}
	}
	
	public override void _Process(double delta)
	{
		if (HasQueuedCollapsables) CycleCollapsables();
		if (HasQueuedDestructions) CycleDestructions();
	}
	
	// --------------------------------------------------
	// destructables
	// --------------------------------------------------
	public void QueueDestruction((Vector3 At, string Type, float ScaleMult)[] Dests)
	{
		CurrentDestructions += Dests.Length;
		for (int I = 0; I < CurrentDestructions; I++)
		{
			DestructibleQueue[CurrentDestructions - 1 - I] = Dests[I];
		}
		
		HasQueuedDestructions = true;
	}
	
	public void QueueDestruction(Vector3 At, string Type, float ScaleMult = 1f)
	{
		CurrentDestructions += 1;
		DestructibleQueue[CurrentDestructions - 1] = (At, Type, ScaleMult);
		
		HasQueuedDestructions = true;
	}
	
	private void CycleDestructions()
	{
		for (int I = 0; I < CurrentDestructions; I++)
		{
			(Vector3 At, string Type, float ScaleMult) QueDest = DestructibleQueue[I];
			if (Destructions.TryGetValue(QueDest.Type, out ArrayMesh DestMesh))
			{
				Vector3 Orientation = new Vector3(
					Mathf.DegToRad(GameManager.Rng.RandfRange(0f, 360f)), 
					Mathf.DegToRad(GameManager.Rng.RandfRange(0f, 360f)), 
					Mathf.DegToRad(GameManager.Rng.RandfRange(0f, 360f)));
			
				Node[] Hits = GrabDest(QueDest.At, 2f);
				foreach (Node Hit in Hits)
				{
					switch (Hit)
					{
						case Destructible NewDestructible :
							Get.GlobalPosition = QueDest.At;
							Get.GlobalRotation = Orientation;
							Get.Scale = Vector3.One * NewDestructible.DestScalMult * QueDest.ScaleMult;
							NewDestructible.Mesh.Mesh = MeshOp.Difference((ArrayMesh)NewDestructible.Mesh.Mesh, DestMesh, NewDestructible.Mesh.GlobalTransform, Get.GlobalTransform);
							NewDestructible.Collider.Shape = NewDestructible.Mesh.Mesh.CreateTrimeshShape();
							if (!NewDestructible.Init) NewDestructible.Initiate(QueDest.At);
							break;
						case ICollapsable NewICollapsable :
							QueueCollapsable((ICollapsable)Hit, QueDest.At);
							break;
					}
				}
			}
		}
		
		CurrentDestructions = 0;
		HasQueuedDestructions = false;
	}
	
	// --------------------------------------------------
	// collapsables
	// --------------------------------------------------
	public void QueueCollapsable(ICollapsable[] Colls, Vector3 At)
	{
		foreach (ICollapsable Coll in Colls)
		{
			bool NotFound = true;
			
			for (int I = 0; I < CurrentCollapsables; I++)
			{
				if (CollapsableQueue[I].Coll == Coll) NotFound = false;
			}
			
			if (NotFound)
			{
				CurrentCollapsables += 1;
				CollapsableQueue[CurrentCollapsables - 1] = (Coll, At);
			}
		}
		
		HasQueuedCollapsables = true;
	}
	
	public void QueueCollapsable(ICollapsable Coll, Vector3 At)
	{
		for (int I = 0; I < CurrentCollapsables; I++)
		{
			if (CollapsableQueue[I].Coll == Coll) return;
		}
		
		CurrentCollapsables += 1;
		CollapsableQueue[CurrentCollapsables - 1] = (Coll, At);
		
		HasQueuedCollapsables = true;
	}
	
	private void CycleCollapsables()
	{
		for (int I = 0; I < CurrentCollapsables; I++)
		{
			CollapsableQueue[I].Coll.Tag(CollapsableQueue[I].At);
		}
		
		CurrentCollapsables = 0;
		HasQueuedCollapsables = false;
	}
	
	private Node[] GrabDest(Vector3 At, float SphereSize)
	{
		Node[] Hits = new Node[0];
		
		var Result = GameManager.Spherecast(At, SphereSize, (1 << 1 - 1) | (1 << 4 - 1));
		if (!Result.DidHit) return Hits;
		
		foreach (Node Hit in Result.Colliders)
		{
			Array.Resize(ref Hits, Hits.Length + 1);
			Hits[Hits.Length - 1] = Hit;
		}
		
		return Hits;
	}
}
