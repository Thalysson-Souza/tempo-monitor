using TempoMonitor.Domain.Entities;
using TempoMonitor.Application.DTOs.Locations;

namespace TempoMonitor.Application.Abstractions.Locations;

public interface ILocationRepository
{
    Task AddAsync(Location location);
    // Task<List<Location>> GetAllAsync();
    Task<List<Location>> GetAllAsync(GetLocationsInput input);
    Task<Location?> GetByIdAsync(Guid id);
    Task<Location?> UpdateAsync(Location location);
}
