using Civilization.Core.Cities;

namespace Civilization.Tests.Cities;

public class CityTests
{
    [Fact]
    public void Constructor_CreatesCity()
    {
        City city = new(
            id: 1,
            name: "Rome",
            x: 10,
            y: 15
        );

        Assert.Equal(1, city.Id);
        Assert.Equal("Rome", city.Name);
        Assert.Equal(10, city.X);
        Assert.Equal(15, city.Y);
        Assert.Equal(1, city.Population);
    }

    [Fact]
    public void Constructor_RejectsInvalidId()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new City(
                0,
                "Rome",
                10,
                15
            )
        );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RejectsInvalidName(
        string? name)
    {
        Assert.Throws<ArgumentException>(
            () => new City(
                1,
                name!,
                10,
                15
            )
        );
    }

    [Fact]
    public void Constructor_TrimsCityName()
    {
        City city = new(
            1,
            "  Rome  ",
            10,
            15
        );

        Assert.Equal("Rome", city.Name);
    }

    [Fact]
    public void Constructor_StartsWithPopulationOne()
    {
        City city = new(
            1,
            "Rome",
            10,
            15
        );

        Assert.Equal(1, city.Population);
    }
}