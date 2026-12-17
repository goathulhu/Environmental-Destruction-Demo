using Godot;
using System.Collections.Generic;

public partial class GameManager : Node3D
{
	// collision layers
	// 01 default
	// 02 player
	// 03
	private float DeltaTime = 0f;
	
	public float GlobalDeltaTime = 0f;
	public float GlobalTimeScale = 1f;
	
	// references
	public InputManager InputManager;
	public Console Console;
	public Player Player;
	public ProjectileManager ProjectileManager;
	public DestructionManager DestructionManager;
	public Hud Hud;
	public Viewmodel Viewmodel;

	public RandomNumberGenerator Rng = new RandomNumberGenerator();

	private bool ConsoleOpen;

	[ExportCategory("Fps Display")]
	[Export] private RichTextLabel FpsLabel;
	private float FpsTimer;
	private float CumFps;
	private int HowManyFps;

	[ExportCategory("Map Generation")]
	[Export] public PackedScene DummyMap;
	[Export] public PackedScene TerrainChunkPrefab;
	[Export] public PackedScene FoliageChunkPrefab;
	[Export] public PackedScene PropChunkPrefab;
	[Export] public PackedScene PoiChunkPrefab;
	public Map CurrentMap;
	
	[ExportCategory("PhysicsCasts")]
	[Export] RayCast3D Ray;
	[Export] ShapeCast3D Sphere;
	[Export] ShapeCast3D Box;
	
	[ExportCategory("GDShaderBridge")]
	[Export] Node GDSB;
	
	// noise
	private FastNoiseLite NoisePerlin = new FastNoiseLite();
	private FastNoiseLite NoiseWall = new FastNoiseLite();
	
	public override void _Ready()
	{
		InputManager = (InputManager)GetTree().Root.FindChild("InputManager", true, false);
		Console = (Console)GetTree().Root.FindChild("Console", true, false);
		Player = (Player)GetTree().Root.FindChild("Player", true, false);
		ProjectileManager = (ProjectileManager)GetTree().Root.FindChild("ProjectileManager", true, false);
		DestructionManager = (DestructionManager)GetTree().Root.FindChild("DestructionManager", true, false);
		Hud = (Hud)GetTree().Root.FindChild("Hud", true, false);
		Viewmodel = (Viewmodel)GetTree().Root.FindChild("Viewmodel", true, false);
		
		NoisePerlin.SetNoiseType(FastNoiseLite.NoiseTypeEnum.Perlin);
		NoisePerlin.SetFractalType(FastNoiseLite.FractalTypeEnum.None);
		
		NoiseWall.SetNoiseType(FastNoiseLite.NoiseTypeEnum.Simplex);
		NoiseWall.SetFractalType(FastNoiseLite.FractalTypeEnum.None);
		NoiseWall.SetSeed(696969);
		NoiseWall.SetFrequency(1024f);
		
		//var NewMap = DummyMap.Instantiate();
		//AddChild(NewMap);
		//CurrentMap = (Map)NewMap;
		//CurrentMap.Init(this, 696969);
	}

	public override void _Process(double delta)
	{
		GlobalDeltaTime = (float)delta * GlobalTimeScale;
		DeltaTime = GlobalDeltaTime;

		FpsTimer += DeltaTime;
		CumFps += 1f / DeltaTime;
		HowManyFps++;
		if (FpsTimer >= 0.2f)
		{
			//FpsLabel.Text = "[color=666666]" + (int)(CumFps / HowManyFps) + "fps\n" + DeltaTime * 1000f + "ms";
			FpsLabel.Text = (int)(CumFps / HowManyFps) + "fps\n" + DeltaTime * 1000f + "ms";
			CumFps = 0f;
			HowManyFps = 0;
			FpsTimer = 0f;
		}
	}
	
	public void OpenConsole()
	{
		ConsoleOpen = true;
	}

	public void CloseConsole()
	{
		ConsoleOpen = false;
	}

	public bool IsConsoleOpen()
	{
		return ConsoleOpen;
	}
	
	public (bool DidHit, Vector3 Position, Vector3 Normal, Node Collider) Raycast(Vector3 From, Vector3 To, uint CollisionMask)
	{
		Ray.GlobalPosition = From;
		Ray.TargetPosition = To - From;
		Ray.CollisionMask = CollisionMask;
		
		Ray.ForceRaycastUpdate();
		
		return (Ray.IsColliding(), Ray.GetCollisionPoint(), Ray.GetCollisionNormal(), (Node)Ray.GetCollider());
	}
	
	public (bool DidHit, Node[] Colliders) Spherecast(Vector3 At, float Radius, uint CollisionMask)
	{
		Sphere.GlobalPosition = At;
		((SphereShape3D)Sphere.Shape).Radius = Radius;
		Sphere.CollisionMask = CollisionMask;
		
		Sphere.ForceShapecastUpdate();
		
		int Count = Sphere.GetCollisionCount();
		Node[] Colliders = new Node[Count];
		for (int I = 0; I < Count; I++)
		{
			Colliders[I] = (Node)Sphere.GetCollider(I);
		}
		
		return (Sphere.IsColliding(), Colliders);
	}
	
	public (bool DidHit, Node[] Colliders) Boxcast(Vector3 At, Vector3 Size, uint CollisionMask)
	{
		Box.GlobalPosition = At;
		((BoxShape3D)Box.Shape).Size = Size;
		Box.CollisionMask = CollisionMask;
		
		Box.ForceShapecastUpdate();
		
		int Count = Box.GetCollisionCount();
		Node[] Colliders = new Node[Count];
		for (int I = 0; I < Count; I++)
		{
			Colliders[I] = (Node)Box.GetCollider(I);
		}
		
		return (Box.IsColliding(), Colliders);
	}

	public float SamplePerlinNoise(int Seed, Vector2 Position, float Scale, float Height)
	{
		NoisePerlin.SetSeed(Seed);
		
		return ((NoisePerlin.GetNoise2D(Position.X * Scale, Position.Y * Scale) + 1f) * 0.5f) * Height;
	}
	
	public int SampleWallNoise(Vector3 Position, int Count)
	{
		return Mathf.FloorToInt(NoiseWall.GetNoise2D(Mathf.Round(Position.X * 8f), Mathf.Round(Position.Z * 8f)) * (Count * 0.5f) + (Count * 0.5f));
	}
	
	public float SampleRawWallNoise(Vector3 Position)
	{
		return NoiseWall.GetNoise2D(Mathf.Round((Position.X + 0.4f) * 2.5f), Mathf.Round((Position.Z + 0.4f) * 2.5f)) * 1.5f + 1.5f;
	}
	
	public void SetMaterialValue(GeometryInstance3D Subject, string Name, bool Value) => 
		GDSB.Call("SetBoolValue", Subject, Name, Value);
	public void SetMaterialValue(GeometryInstance3D Subject, string Name, int Value) => 
		GDSB.Call("SetIntValue", Subject, Name, Value);
	public void SetMaterialValue(GeometryInstance3D Subject, string Name, float Value) => 
		GDSB.Call("SetFloatValue", Subject, Name, Value);
	public void SetMaterialValue(GeometryInstance3D Subject, string Name, Vector2 Value) => 
		GDSB.Call("SetVector2Value", Subject, Name, Value);
	public void SetMaterialValue(GeometryInstance3D Subject, string Name, Vector3 Value) => 
		GDSB.Call("SetVector3Value", Subject, Name, Value);
	public void SetMaterialValue(GeometryInstance3D Subject, string Name, Vector4 Value) => 
		GDSB.Call("SetVector4Value", Subject, Name, Value);
	public void SetMaterialValue(GeometryInstance3D Subject, string Name, ImageTexture Value) => 
		GDSB.Call("SetImageTextureValue", Subject, Name, Value);
}
