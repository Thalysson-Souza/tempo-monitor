using TempoMonitor.Application.Abstractions.Locations;
using TempoMonitor.Application.DTOs.Locations;
using TempoMonitor.Application.UseCases.Locations;
using TempoMonitor.Domain.Entities;

namespace TempoMonitor.Application.Tests.Fakes;

public class FakeLocationRepository : ILocationRepository
{
    public List<Location> Locations { get; } = [];

    public Task AddAsync(Location location)
    {
        Locations.Add(location);
        return Task.CompletedTask;
    }

    public Task<List<Location>> GetAllAsync(GetLocationsInput input)
    {
        var query = Locations.AsQueryable();

        if (!string.IsNullOrWhiteSpace(input.Name))
        {
            var name = input.Name.Trim().ToLower();
            query = query.Where(location => location.Name.ToLower().Contains(name));
        }
        if (input.IsActive.HasValue)
        {
            query = query.Where(location => location.IsActive == input.IsActive.Value);
        }
        var pagedQuery = query
            .OrderBy(location => location.Name)
            .ThenBy(location => location.Id)
            .Skip((input.Page - 1) * input.PageSize)
            .Take(input.PageSize);

        return Task.FromResult(pagedQuery.ToList());
    }

    public Task<Location?> GetByIdAsync(Guid id)
    {
        var location = Locations.FirstOrDefault(location => location.Id == id);
        return Task.FromResult(location);
    }

    public async Task<Location?> UpdateAsync(Location location)
    {
        var existingLocation = await GetByIdAsync(location.Id);

        if (existingLocation is null)
        {
            return null;
        }

        existingLocation.Name = location.Name;
        existingLocation.City = location.City;
        existingLocation.Latitude = location.Latitude;
        existingLocation.Longitude = location.Longitude;
        existingLocation.IsActive = location.IsActive;

        return existingLocation;
    }
}
