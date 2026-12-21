using Godot;

using Civilization.Core.World;
using Civilization.Core.Generation;
using Civilization.Presentation;

public partial class Main : Node2D
{
	private const int MapWidth = 80;
	private const int MapHeight = 50;

	private WorldMap _world = null!;

	public WorldMap World => _world;

	public override void _Ready()
	{
		// Create the world.
		IWorldGenerator generator = new NoiseWorldGenerator();

		int seed = (int)GD.Randi();

		_world = generator.Generate(
			MapWidth,
			MapHeight,
			seed
		);

		// Render the world.
		TileMapLayer terrain =
			GetNode<TileMapLayer>("Terrain");

		TerrainRenderer renderer = new(terrain);

		renderer.Render(_world);

		// Give the selection system access to the world.
		GetNode<TileSelection>("TileSelection")
			.SetWorld(_world);

		// Update the camera after terrain generation.
		GetNode<CameraController>("Camera2D")
			.CallDeferred("RefreshMapBounds");

		GD.Print($"Generated world with seed: {seed}");
	}
}
