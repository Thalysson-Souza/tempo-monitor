using TempoMonitor.Application.DTOs.Locations;
using TempoMonitor.Application.Tests.Fakes;
using TempoMonitor.Application.UseCases.Locations;
using TempoMonitor.Domain.Entities;

namespace TempoMonitor.Application.Tests.UseCases.Locations;

public class GetAllLocationsTests
{
    [Fact]
    public async Task Execute_ShouldReturnAllLocations()
    {
        var repository = new FakeLocationRepository();

        repository.Locations.Add(new Location
        {
            Id = Guid.NewGuid(),
            Name = "Casa",
            City = "Sao Paulo",
            Latitude = -23.5505,
            Longitude = -46.6333,
            IsActive = true
        });

        repository.Locations.Add(new Location
        {
            Id = Guid.NewGuid(),
            Name = "Trabalho",
            City = "Sao Paulo",
            Latitude = -23.56,
            Longitude = -46.65,
            IsActive = true
        });

        var useCase = new GetAllLocations(repository);


        var locations = await useCase.ExecuteAsync(new GetLocationsInput());

        Assert.Equal(2, locations.Count);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldFilterLocations_WhenNameIsProvided()
    {
        var repository = new FakeLocationRepository();

        repository.Locations.Add(new Location
        {
            Id = Guid.NewGuid(),
            Name = "Casa Principal",
            City = "Sao Paulo",
            Latitude = -23.5505,
            Longitude = -46.6333,
            IsActive = true
        });

        repository.Locations.Add(new Location
        {
            Id = Guid.NewGuid(),
            Name = "Trabalho",
            City = "Sao Paulo",
            Latitude = -23.56,
            Longitude = -46.65,
            IsActive = true
        });

        var useCase = new GetAllLocations(repository);

        var input = new GetLocationsInput
        {
            Name = "Casa"
        };

        var locations = await useCase.ExecuteAsync(input);

        var location = Assert.Single(locations);
        Assert.Equal("Casa Principal", location.Name);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldFilterLocations_WhenStatusTrueIsProvided()
    {
        var repository = new FakeLocationRepository();

        repository.Locations.Add(new Location
        {
            Id = Guid.NewGuid(),
            Name = "Trabalho",
            City = "Sao Paulo",
            Latitude = -23.5505,
            Longitude = -46.6333,
            IsActive = true
        });

        repository.Locations.Add(new Location
        {
            Id = Guid.NewGuid(),
            Name = "Casa",
            City = "Sao Paulo",
            Latitude = -23.56,
            Longitude = -46.65,
            IsActive = false
        });

        var useCase = new GetAllLocations(repository);

        var input = new GetLocationsInput
        {
            IsActive = true
        };

        var locations = await useCase.ExecuteAsync(input);

        var location = Assert.Single(locations);
        Assert.Equal("Trabalho", location.Name);
        Assert.True(location.IsActive);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldFilterLocations_WhenStatusFalseIsProvided()
    {
        var repository = new FakeLocationRepository();

        repository.Locations.Add(new Location
        {
            Id = Guid.NewGuid(),
            Name = "Trabalho",
            City = "Sao Paulo",
            Latitude = -23.5505,
            Longitude = -46.6333,
            IsActive = true
        });

        repository.Locations.Add(new Location
        {
            Id = Guid.NewGuid(),
            Name = "Casa",
            City = "Sao Paulo",
            Latitude = -23.56,
            Longitude = -46.65,
            IsActive = false
        });

        var useCase = new GetAllLocations(repository);

        var input = new GetLocationsInput
        {
            IsActive = false
        };

        var locations = await useCase.ExecuteAsync(input);

        var location = Assert.Single(locations);
        Assert.Equal("Casa", location.Name);
        Assert.False(location.IsActive);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnSecondPage_WhenPaginationIsProvided()
    {
        var repository = new FakeLocationRepository();

        foreach (var name in new[] { "Local C", "Local A", "Local B" })
        {
            repository.Locations.Add(new Location
            {
                Id = Guid.NewGuid(),
                Name = name,
                IsActive = true
            });
        }

        var useCase = new GetAllLocations(repository);

        var input = new GetLocationsInput
        {
            Page = 2,
            PageSize = 2
        };

        var locations = await useCase.ExecuteAsync(input);

        var location = Assert.Single(locations);
        Assert.Equal("Local C", location.Name);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    public async Task ExecuteAsync_ShouldThrowArgumentException_WhenPaginationIsInvalid(
        int page,
        int pageSize
    )
    {
        var repository = new FakeLocationRepository();
        var useCase = new GetAllLocations(repository);

        var input = new GetLocationsInput
        {
            Page = page,
            PageSize = pageSize
        };

        await Assert.ThrowsAsync<ArgumentException>(() => useCase.ExecuteAsync(input));
    }
}