using TempoMonitor.Application.Abstractions.Locations;
using TempoMonitor.Application.DTOs.Locations;
using TempoMonitor.Domain.Entities;

namespace TempoMonitor.Application.UseCases.Locations;

public class GetAllLocations
{
    private readonly ILocationRepository _locationRepository;

    public GetAllLocations(ILocationRepository locationRepository)
    {
        _locationRepository = locationRepository;
    }

    public async Task<List<Location>> ExecuteAsync(GetLocationsInput input)
    {
        if (input.Page <= 0)
            throw new ArgumentException("Page must be greater than 0.");
        if (input.PageSize <= 0 || input.PageSize > 100)
            throw new ArgumentException("PageSize must be between 1 and 100.");

        return await _locationRepository.GetAllAsync(input);
    }
}