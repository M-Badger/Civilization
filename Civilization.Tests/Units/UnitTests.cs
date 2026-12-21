using Civilization.Core;
using Civilization.Core.Units;
using Civilization.Core.World;

namespace Civilization.Tests.Units;

public class UnitTests
{
    [Fact]
    public void PlaceUnit_CreatesSettler()
    {
        WorldMap world = new(80, 50);
        GameState game = new(world);

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        Assert.Equal(1, settler.Id);
        Assert.Equal(UnitType.Settler, settler.Type);
        Assert.Equal(10, settler.X);
        Assert.Equal(15, settler.Y);
    }

    [Fact]
    public void PlaceUnit_RejectsUnknownUnitType()
    {
        GameState game = new(new WorldMap(80, 50));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => game.PlaceUnit(
                (UnitType)999,
                10,
                15
            )
        );
    }
}