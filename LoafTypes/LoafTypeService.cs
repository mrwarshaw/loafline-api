using Microsoft.EntityFrameworkCore;
using System.Linq;

public class LoafTypeService : ILoafTypeService
{
    private LoaflineDbContext _dbContext;
    private ILogger<LoafTypeService> _logger;

    public LoafTypeService(LoaflineDbContext dbContext, ILogger<LoafTypeService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<LoafTypeDto> CreateLoafTypeAsync(CreateLoafTypeDto command)
    {
        var loafType = LoafType.Create(command.name, command.ingredients, command.pictureUrl);

        await _dbContext.LoafTypes.AddAsync(loafType);
        await _dbContext.SaveChangesAsync();

        return new LoafTypeDto(loafType.Id, loafType.Name, loafType.Ingredients, loafType.PictureUrl);
    }

    public async Task DeleteLoafTypeAsync(Guid id)
    {
        var loafTypeToDelete = await _dbContext.LoafTypes.FindAsync(id);

        if (loafTypeToDelete != null)
        {
            _dbContext.LoafTypes.Remove(loafTypeToDelete);
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<LoafTypeDto>> GetAllLoafTypesAsync()
    {
        return await _dbContext.LoafTypes
                .AsNoTracking()
                .Select(loafType => new LoafTypeDto(
                    loafType.Id,
                    loafType.Name,
                    loafType.Ingredients,
                    loafType.PictureUrl
                )).ToListAsync();
    }

    public async Task<LoafTypeDto?> GetLoafTypeByIdAsync(Guid id)
    {
        var loafType = await _dbContext.LoafTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(lt => lt.Id == id);

        if (loafType == null)
            return null;

        return new LoafTypeDto(
            loafType.Id,
            loafType.Name,
            loafType.Ingredients,
            loafType.PictureUrl
        );
    }

    public async Task UpdateLoafTypeAsync(Guid id, UpdateLoafTypeDto command)
    {
        var loafTypeToUpdate = await _dbContext.LoafTypes.FindAsync(id);

        if (loafTypeToUpdate is null)
            throw new ArgumentNullException("Invalid loaf type id");

        loafTypeToUpdate.Update(command.name, command.ingredients, command.pictureUrl);
        await _dbContext.SaveChangesAsync();
    }
}