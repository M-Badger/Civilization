using Godot;
using Civilization.Core;
using Civilization.Core.Units;

namespace Civilization.Presentation;

public partial class UnitRenderer : Node2D
{
	private TileMapLayer _terrain = null!;

	public override void _Ready()
	{
		_terrain = GetNode<TileMapLayer>("../Terrain");
	}

	public void Render(GameState game)
	{
		// Remove previously rendered units.
		foreach (Node child in GetChildren())
		{
			RemoveChild(child);
			child.QueueFree();
		}

		foreach (Unit unit in game.Units)
		{
			CreateUnitVisual(unit);
		}
	}

	private void CreateUnitVisual(Unit unit)
	{
		Vector2I mapPosition = new(unit.X, unit.Y);

		// Convert map coordinates to the terrain layer's
		// local coordinate system.
		Vector2 terrainPosition =
			_terrain.MapToLocal(mapPosition);

		// Convert into the Units node's coordinate system.
		Vector2 worldPosition =
			_terrain.ToGlobal(terrainPosition);

		Vector2 localPosition =
			ToLocal(worldPosition);

		Node2D unitVisual = new()
		{
			Name = $"Unit_{unit.Id}",
			Position = localPosition
		};

		AddChild(unitVisual);

		Label label = new()
		{
			Text = "S",
			Position = new Vector2(-8, -24),
			Size = new Vector2(16, 24),
			HorizontalAlignment =
				HorizontalAlignment.Center,
			VerticalAlignment =
				VerticalAlignment.Center,
			MouseFilter = Control.MouseFilterEnum.Ignore
		};

		label.AddThemeColorOverride(
			"font_color",
			Colors.White
		);

		label.AddThemeColorOverride(
			"font_shadow_color",
			Colors.Black
		);

		label.AddThemeConstantOverride(
			"shadow_offset_x",
			1
		);

		label.AddThemeConstantOverride(
			"shadow_offset_y",
			1
		);

		unitVisual.AddChild(label);
	}
}
