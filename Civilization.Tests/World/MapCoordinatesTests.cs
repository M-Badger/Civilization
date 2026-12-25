using Civilization.Core.World;

namespace Civilization.Tests.World;

public class MapCoordinatesTests
{
    [Theory]
    [InlineData(0, 0, 0, 0)]
    [InlineData(3, 2, 6, 2)]
    [InlineData(3, 3, 7, 3)]
    [InlineData(5, 4, 10, 4)]
    public void FromStorage_ProducesDoubledCoordinates(
        int column,
        int row,
        int expectedX,
        int expectedY)
    {
        MapPosition position =
            MapCoordinates.FromStorage(column, row);

        Assert.Equal(expectedX, position.X);
        Assert.Equal(expectedY, position.Y);
        Assert.True(position.HasValidParity);
    }

    [Theory]
    [InlineData(0, 0, 0, 0)]
    [InlineData(6, 2, 3, 2)]
    [InlineData(7, 3, 3, 3)]
    public void ToStorage_ProducesOriginalCoordinates(
        int x,
        int y,
        int expectedColumn,
        int expectedRow)
    {
        var storage = MapCoordinates.ToStorage(
            new MapPosition(x, y)
        );

        Assert.Equal(expectedColumn, storage.Column);
        Assert.Equal(expectedRow, storage.Row);
    }

    [Fact]
    public void ToStorage_RejectsInvalidParity()
    {
        MapPosition position = new(4, 3);

        Assert.Throws<ArgumentException>(
            () => MapCoordinates.ToStorage(position)
        );
    }

    [Fact]
    public void StorageConversion_RoundTrips()
    {
        for (int row = 0; row < 20; row++)
        {
            for (int column = 0; column < 20; column++)
            {
                MapPosition position =
                    MapCoordinates.FromStorage(column, row);

                var storage =
                    MapCoordinates.ToStorage(position);

                Assert.Equal(column, storage.Column);
                Assert.Equal(row, storage.Row);
            }
        }
    }
}