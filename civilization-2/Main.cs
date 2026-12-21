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

	private Button _endTurnButton = null!;
	private Label _turnLabel = null!;
	private Label _unitNameLabel = null!;
	private Label _positionLabel = null!;
	private Label _movementLabel = null!;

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
		
		TileMapLayer terrain = GetNode<TileMapLayer>("Terrain");
		
		TerrainRenderer renderer = new(terrain);
		renderer.Render(_world);
		
		_unitRenderer = GetNode<UnitRenderer>("Units");
		_unitRenderer.Render(_game);

		// Give the selection system access to the world.
		GetNode<TileSelection>("TileSelection").SetWorld(_world);
		GetNode<TileSelection>("TileSelection").TileLeftClicked += OnTileLeftClicked;
		GetNode<TileSelection>("TileSelection").TileRightClicked += OnTileRightClicked;

		// Update the camera after terrain generation.
		GetNode<CameraController>("Camera2D").CallDeferred("RefreshMapBounds");

		_endTurnButton = GetNode<Button>("GameUI/TurnPanel/VBoxContainer/EndTurnButton");

		_turnLabel = GetNode<Label>("GameUI/TurnPanel/VBoxContainer/TurnLabel");
		_endTurnButton.Pressed += OnEndTurnPressed;
		UpdateTurnDisplay();

		_unitNameLabel = GetNode<Label>("GameUI/UnitInfoPanel/VBoxContainer/UnitNameLabel");
		_positionLabel = GetNode<Label>("GameUI/UnitInfoPanel/VBoxContainer/PositionLabel");
		_movementLabel = GetNode<Label>("GameUI/UnitInfoPanel/VBoxContainer/MovementLabel");

		UpdateUnitInfo();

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

	private void OnTileLeftClicked(Vector2I coordinates)
	{
		if (!_game.World.IsValidCoordinate(
			coordinates.X,
			coordinates.Y))
		{
			return;
		}

		Unit? clickedUnit = _game.Units.FirstOrDefault(
			unit =>
				unit.X == coordinates.X &&
				unit.Y == coordinates.Y
		);

		if (clickedUnit is null)
		{
			DeselectUnit();
			return;
		}

		// Clicking the selected unit again deselects it.
		if (_selectedUnit?.Id == clickedUnit.Id)
		{
			DeselectUnit();
			return;
		}

		SelectUnit(clickedUnit);
	}

	private void SelectUnit(Unit unit)
	{
		_selectedUnit = unit;

		UpdateUnitInfo();

		GD.Print(
			$"Selected {unit.Type} #{unit.Id} " +
			$"at ({unit.X}, {unit.Y}). " +
			$"Movement: {unit.MovementPointsRemaining}"
		);
	}

	private void DeselectUnit()
	{
		if (_selectedUnit is null)
			return;

		GD.Print(
			$"Deselected {_selectedUnit.Type} " +
			$"#{_selectedUnit.Id}"
		);

		_selectedUnit = null;

		UpdateUnitInfo();
	}

	private void OnTileRightClicked(Vector2I coordinates)
	{
		if (_selectedUnit is null)
			return;

		bool moved = _game.TryMoveUnit(
			_selectedUnit.Id,
			coordinates.X,
			coordinates.Y
		);

		if (!moved)
		{
			GD.Print(
				$"Cannot move {_selectedUnit.Type} " +
				$"#{_selectedUnit.Id} to " +
				$"({coordinates.X}, {coordinates.Y})"
			);

			return;
		}

		_unitRenderer.Render(_game);

		UpdateUnitInfo();

		GD.Print(
			$"Moved {_selectedUnit.Type} " +
			$"#{_selectedUnit.Id} to " +
			$"({coordinates.X}, {coordinates.Y}). " +
			$"Movement remaining: " +
			$"{_selectedUnit.MovementPointsRemaining}"
		);
	}

	private void OnEndTurnPressed()
	{
		_game.EndTurn();

		UpdateTurnDisplay();
		UpdateUnitInfo();

		GD.Print(
			$"Turn {_game.TurnNumber} started."
		);

		if (_selectedUnit is not null)
		{
			GD.Print(
				$"{_selectedUnit.Type} " +
				$"#{_selectedUnit.Id}: " +
				$"{_selectedUnit.MovementPointsRemaining} " +
				"movement points remaining."
			);
		}
	}

	private void UpdateTurnDisplay()
	{
		_turnLabel.Text = $"Turn {_game.TurnNumber}";
	}

	private void UpdateUnitInfo()
	{
		if (_selectedUnit is null)
		{
			_unitNameLabel.Text = "No unit selected";
			_positionLabel.Text = "";
			_movementLabel.Text = "";

			return;
		}

		Unit unit = _selectedUnit;

		UnitDefinition definition =
			UnitDefinitions.Get(unit.Type);

		_unitNameLabel.Text =
			$"{unit.Type} #{unit.Id}";

		_positionLabel.Text =
			$"Position: ({unit.X}, {unit.Y})";

		_movementLabel.Text =
			$"Movement: {unit.MovementPointsRemaining} / " +
			$"{definition.MovementPoints}";
	}
}