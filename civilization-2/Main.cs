using Godot;

using System;

using Civilization.Core;
using Civilization.Core.World;
using Civilization.Core.Generation;
using Civilization.Presentation;
using Civilization.Core.Units;

public partial class Main : Node2D
{
	private const int MapWidth = 80;
	private const int MapHeight = 50;

	private WorldMap _world = null!;

	private GameState _game = null!;

	private UnitRenderer _unitRenderer = null!;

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

		_game = new GameState(_world);
		
		PlaceStartingSettler();
		
		TileMapLayer terrain =
			GetNode<TileMapLayer>("Terrain");
		
		TerrainRenderer renderer = new(terrain);
		renderer.Render(_world);
		
		_unitRenderer = GetNode<UnitRenderer>("Units");
		_unitRenderer.Render(_game);

		// Give the selection system access to the world.
		GetNode<TileSelection>("TileSelection")
			.SetWorld(_world);

		// Update the camera after terrain generation.
		GetNode<CameraController>("Camera2D")
			.CallDeferred("RefreshMapBounds");

		GD.Print($"Generated world with seed: {seed}");
	}

	private void PlaceStartingSettler()
	{
		int centreX = _world.Width / 2;
		int centreY = _world.Height / 2;

		int bestX = -1;
		int bestY = -1;
		int bestDistance = int.MaxValue;

		for (int y = 0; y < _world.Height; y++)
		{
			for (int x = 0; x < _world.Width; x++)
			{
				if (_world.GetTile(x, y).Terrain !=
					TerrainType.Grassland)
				{
					continue;
				}

				int distance =
					Math.Abs(x - centreX) +
					Math.Abs(y - centreY);

				if (distance < bestDistance)
				{
					bestDistance = distance;
					bestX = x;
					bestY = y;
				}
			}
		}

		if (bestX < 0)
		{
			GD.PushWarning(
				"No Grassland tile available for starting Settler."
			);

			return;
		}

		Unit settler = _game.PlaceUnit(
			UnitType.Settler,
			bestX,
			bestY
		);

		GD.Print(
			$"Created Settler #{settler.Id} " +
			$"at ({settler.X}, {settler.Y})"
		);
	}
}