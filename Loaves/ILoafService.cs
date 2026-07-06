public interface ILoafService
{
    Task<LoafDto> CreateLoafAsync(CreateLoafDto command);
    Task<LoafDto?> GetLoafByIdAsync(Guid loafId);
    Task<IEnumerable<LoafDto>> GetAllLoavesAsync();
    Task UpdateLoafAsync(Guid id, UpdateLoafDto command);
    Task DeleteLoafAsync(Guid id);
}