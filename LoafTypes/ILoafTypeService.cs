public interface ILoafTypeService
{
    Task<LoafTypeDto> CreateLoafTypeAsync(CreateLoafTypeDto command);
    Task<LoafTypeDto?> GetLoafTypeByIdAsync(Guid id);
    Task<IEnumerable<LoafTypeDto>> GetAllLoafTypesAsync();
    Task UpdateLoafTypeAsync(Guid id, UpdateLoafTypeDto command);
    Task DeleteLoafTypeAsync(Guid id);
}