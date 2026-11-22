using Godot;
using System;

public abstract partial class DestructionPlaceholder : Node3D
{
	public virtual PackedScene Spawn(Destructible Dest)
	{
		return null;
	}
}
