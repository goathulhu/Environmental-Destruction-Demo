using Godot;
using System;

public partial class DPBasic : DestructionPlaceholder
{
	[Export] PackedScene Prefab;
	
	public override PackedScene Spawn(Destructible Dest)
	{
		return Prefab;
	}
}
