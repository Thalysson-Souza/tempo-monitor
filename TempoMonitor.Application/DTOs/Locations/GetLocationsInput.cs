namespace TempoMonitor.Application.DTOs.Locations
{
    public class GetLocationsInput
    {
        public string? Name { get; set; }
        public bool? IsActive { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}