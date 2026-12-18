using Godot;
using ManifoldNET;
using System.Collections.Generic;

public static class MeshOp
{
	private static Manifold ArrayMeshToManifold(ArrayMesh NewArrayMesh, Transform3D Transform)
	{
		List<float> Properties = new();
		List<uint> OutputIndices = new();
		Dictionary<Godot.Vector3, uint> VertexMap = new();
		
		for (int surface = 0; surface < NewArrayMesh.GetSurfaceCount(); surface++)
		{
			Godot.Collections.Array Arrays = NewArrayMesh.SurfaceGetArrays(surface);
			
			Godot.Vector3[] Vertices = (Godot.Vector3[])Arrays[(int)Mesh.ArrayType.Vertex];
			
			int[] Indices = (int[])Arrays[(int)Mesh.ArrayType.Index];
			
			for (int I = 0; I < Indices.Length; I++)
			{
				Godot.Vector3 Vertex = Transform * Vertices[Indices[I]];
				
				if (!VertexMap.TryGetValue(Vertex, out uint Index))
				{
					Index = (uint)VertexMap.Count;
					VertexMap.Add(Vertex, Index);
					
					Properties.Add(Vertex.X);
					Properties.Add(Vertex.Y);
					Properties.Add(Vertex.Z);
				}
				
				OutputIndices.Add(Index);
			}
		}
		
		for (int I = 0; I < OutputIndices.Count; I += 3)
			(OutputIndices[I + 1], OutputIndices[I + 2]) = (OutputIndices[I + 2], OutputIndices[I + 1]);
		
		if (Transform.Basis.Determinant() < 0)
		{
			for (int I = 0; I < OutputIndices.Count; I += 3)
				(OutputIndices[I + 1], OutputIndices[I + 2]) = (OutputIndices[I + 2], OutputIndices[I + 1]);
		}
		
		MeshGL NewMeshGL = new MeshGL(Properties.ToArray(), OutputIndices.ToArray());
		
		return Manifold.Create(NewMeshGL);
	}
	
	private static ArrayMesh ManifoldToArrayMesh(Manifold NewManifold, Transform3D Transform)
	{
		MeshGL NewMeshGL = NewManifold.MeshGL;
		
		float[] Properties = NewMeshGL.VerticesProperties;
		int[] Indices = NewMeshGL.TriangleVertices;
		int PropertyCount = (int)NewMeshGL.PropertiesNumber;
	
		Godot.Vector3[] Vertices = new Godot.Vector3[Indices.Length];
		Godot.Vector3[] Normals = new Godot.Vector3[Indices.Length];
		int[] OutputIndices = new int[Indices.Length];
		
		for (int I = 0; I < Indices.Length; I += 3)
		{
			//Godot.Vector3 a = Transform * GetPosition(Indices[I]);
			//Godot.Vector3 b = Transform * GetPosition(Indices[I + 1]);
			//Godot.Vector3 c = Transform * GetPosition(Indices[I + 2]);
			
			//Godot.Vector3 normal = (b - a).Cross(c - a).Normalized();
			
			for (int J = 0; J < 3; J++)
			{
				int Index = I + J;
				
				int WindingIndex = I + (2 - J);
				
				Vertices[Index] = Transform * GetPosition(Indices[WindingIndex]);
				OutputIndices[Index] = Index;
			}
			
			Godot.Vector3 OutputNormal = -(Vertices[I + 1] - Vertices[I]).Cross(Vertices[I + 2] - Vertices[I]).Normalized();
			
			for (int J = 0; J < 3; J++)
				Normals[I + J] = OutputNormal;
		}
		
		Godot.Collections.Array Arrays = new Godot.Collections.Array();
		Arrays.Resize((int)Mesh.ArrayType.Max);
		
		Arrays[(int)Mesh.ArrayType.Vertex] = Vertices;
		Arrays[(int)Mesh.ArrayType.Normal] = Normals;
		Arrays[(int)Mesh.ArrayType.Index] = OutputIndices;
		
		ArrayMesh Result = new ArrayMesh();
		Result.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, Arrays);
		
		return Result;
		
		Godot.Vector3 GetPosition(int Index)
		{
			int Offset = Index * PropertyCount;
			
			return new Godot.Vector3(
				Properties[Offset], 
				Properties[Offset + 1], 
				Properties[Offset + 2]
			);
		}
	}
	
	public static ArrayMesh Difference(ArrayMesh OriginalArrayMesh, ArrayMesh OtherArrayMesh, Transform3D OriginalTransform, Transform3D OtherTransform)
	{
		Manifold Result = Manifold.Difference(
			ArrayMeshToManifold(OriginalArrayMesh, OriginalTransform), 
			ArrayMeshToManifold(OtherArrayMesh, OtherTransform));
		
		return ManifoldToArrayMesh(Result, OriginalTransform.AffineInverse());
	}
	
	public static ArrayMesh Difference(ArrayMesh OriginalArrayMesh, ArrayMesh OtherArrayMesh, Transform3D OriginalTransform, Transform3D OtherTransform, float MinimumVolume)
	{
		Manifold Result = Decompose(Manifold.Difference(
			ArrayMeshToManifold(OriginalArrayMesh, OriginalTransform), 
			ArrayMeshToManifold(OtherArrayMesh, OtherTransform)), MinimumVolume);;
		
		return ManifoldToArrayMesh(Result, OriginalTransform.AffineInverse());
	}
	
	public static ArrayMesh Union(ArrayMesh OriginalArrayMesh, ArrayMesh OtherArrayMesh, Transform3D OriginalTransform, Transform3D OtherTransform)
	{
		Manifold Result = Manifold.Union(
			ArrayMeshToManifold(OriginalArrayMesh, OriginalTransform), 
			ArrayMeshToManifold(OtherArrayMesh, OtherTransform));
		
		return ManifoldToArrayMesh(Result, OriginalTransform.AffineInverse());
	}
	
	public static ArrayMesh Union(ArrayMesh OriginalArrayMesh, ArrayMesh OtherArrayMesh, Transform3D OriginalTransform, Transform3D OtherTransform, float MinimumVolume)
	{
		Manifold Result = Decompose(Manifold.Union(
			ArrayMeshToManifold(OriginalArrayMesh, OriginalTransform), 
			ArrayMeshToManifold(OtherArrayMesh, OtherTransform)), MinimumVolume);
		
		return ManifoldToArrayMesh(Result, OriginalTransform.AffineInverse());
	}
	
	public static ArrayMesh Intersection(ArrayMesh OriginalArrayMesh, ArrayMesh OtherArrayMesh, Transform3D OriginalTransform, Transform3D OtherTransform)
	{
		Manifold Result = Manifold.Intersection(
			ArrayMeshToManifold(OriginalArrayMesh, OriginalTransform), 
			ArrayMeshToManifold(OtherArrayMesh, OtherTransform));
		
		return ManifoldToArrayMesh(Result, OriginalTransform.AffineInverse());
	}
	
	public static ArrayMesh Intersection(ArrayMesh OriginalArrayMesh, ArrayMesh OtherArrayMesh, Transform3D OriginalTransform, Transform3D OtherTransform, float MinimumVolume)
	{
		Manifold Result = Decompose(Manifold.Intersection(
			ArrayMeshToManifold(OriginalArrayMesh, OriginalTransform), 
			ArrayMeshToManifold(OtherArrayMesh, OtherTransform)), MinimumVolume);
		
		return ManifoldToArrayMesh(Result, OriginalTransform.AffineInverse());
	}
	
	private static Manifold Decompose(Manifold OriginalManifold, double MinimumVolume)
	{
		IReadOnlyList<Manifold> Components = OriginalManifold.Decompose();
		List<Manifold> Retained = new();
		
		foreach (Manifold Component in Components)
			if (GetVolume(Component) >= MinimumVolume) Retained.Add(Component);
		
		return Manifold.Compose(Retained);
	}
	
	private static double GetVolume(Manifold Input)
	{
		MeshGL Mesh = Input.MeshGL;

		float[] Properties = Mesh.VerticesProperties;
		int[] Indices = Mesh.TriangleVertices;
		int PropertyCount = (int)Mesh.PropertiesNumber;
		
		double Volume = 0;
		
		for (int I = 0; I < Indices.Length; I += 3)
		{
			Godot.Vector3 A = GetPosition(Indices[I]);
			Godot.Vector3 B = GetPosition(Indices[I + 1]);
			Godot.Vector3 C = GetPosition(Indices[I + 2]);
			
			Volume += A.Dot(B.Cross(C)) / 6.0;
		}
		
		return System.Math.Abs(Volume);
		
		Godot.Vector3 GetPosition(int Index)
		{
			int Offset = Index * PropertyCount;
			
			return new Godot.Vector3(
				Properties[Offset],
				Properties[Offset + 1],
				Properties[Offset + 2]
			);
		}
	}
}
