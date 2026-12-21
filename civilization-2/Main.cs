using Godot;

using System;
using System.Linq;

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
	public WorldMap World => _world;

	private GameState _game = null!;

	private UnitRenderer _unitRenderer = null!;

	private Unit? _selectedUnit;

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
		GetNode<TileSelection>("TileSelection").TileClicked += OnTileClicked;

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

	private void OnTileClicked(Vector2I coordinates)
	{
		if (!_game.World.IsValidCoordinate(
			coordinates.X,
			coordinates.Y))
		{
			return;
		}

		// Check whether a unit occupies the clicked tile.
		Unit? clickedUnit = _game.Units.FirstOrDefault(
			unit =>
				unit.X == coordinates.X &&
				unit.Y == coordinates.Y
		);

		// Clicking a unit selects it.
		if (clickedUnit is not null)
		{
			SelectUnit(clickedUnit);
			return;
		}

		// Clicking an empty tile with no selected unit
		// retains the existing terrain-selection behaviour.
		if (_selectedUnit is null)
			return;

		// Otherwise, attempt to move the selected unit.
		bool moved = _game.TryMoveUnit(
			_selectedUnit.Id,
			coordinates.X,
			coordinates.Y
		);

		if (moved)
		{
			_unitRenderer.Render(_game);

			GD.Print(
				$"Moved {_selectedUnit.Type} " +
				$"#{_selectedUnit.Id} to " +
				$"({coordinates.X}, {coordinates.Y}). " +
				$"Movement remaining: " +
				$"{_selectedUnit.MovementPointsRemaining}"
			);
		}
		else
		{
			GD.Print(
				$"Cannot move {_selectedUnit.Type} " +
				$"#{_selectedUnit.Id} to " +
				$"({coordinates.X}, {coordinates.Y})"
			);
		}
	}

	private void SelectUnit(Unit unit)
	{
		_selectedUnit = unit;

		GD.Print(
			$"Selected {unit.Type} #{unit.Id} " +
			$"at ({unit.X}, {unit.Y}). " +
			$"Movement: {unit.MovementPointsRemaining}"
		);
	}
}