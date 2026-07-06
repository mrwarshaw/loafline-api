using Microsoft.EntityFrameworkCore;

public class LoafService : ILoafService
{
    private LoaflineDbContext _dbContext;
    private ILogger<LoafService> _logger;

    public LoafService(LoaflineDbContext dbContext, ILogger<LoafService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<LoafDto> CreateLoafAsync(CreateLoafDto command)
    {
        var loafType = _dbContext.LoafTypes.AsNoTracking().FirstOrDefault(lt => lt.Id == command.loafTypeId);
        if (loafType is null)
            throw new ArgumentException($"LoafType with id {command.loafTypeId} not found");
        
        var recipient = _dbContext.Users.AsNoTracking().FirstOrDefault(u => u.Id == command.recipientId);

        var loaf = Loaf.Create(loafType, recipient, command.bakedOn, command.deliveredOn);

        await _dbContext.Loaves.AddAsync(loaf);
        await _dbContext.SaveChangesAsync();

        return new LoafDto(
            loaf.Id,
            new LoafTypeDto(loafType.Id, loafType.Name, loafType.Ingredients, loafType.PictureUrl),
            recipient is null ? null : new UserDto(recipient.Id, recipient.FirstName, recipient.LastName, recipient.Email, recipient.Approved, recipient.Rejected, recipient.ActionedAt, recipient.IsInstanceAdmin, recipient.IsGlobalAdmin),
            loaf.BakedOn,
            loaf.DeliveredOn
        );         
    }

    public async Task DeleteLoafAsync(Guid id)
    {
        var loaf = _dbContext.Loaves.AsNoTracking().FirstOrDefault(l => l.Id == id);

        if (loaf is null)
            throw new ArgumentException("Loaf id not found", nameof(id));

        _dbContext.Loaves.Remove(loaf);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<LoafDto>> GetAllLoavesAsync()
    {
        return await _dbContext.Loaves.AsNoTracking()
            .Select(l => new LoafDto(
                l.Id,
                new LoafTypeDto(
                    l.Type.Id,
                    l.Type.Name,
                    l.Type.Ingredients,
                    l.Type.PictureUrl
                ),
                l.Recipient == null ? null : new UserDto(
                    l.Recipient.Id,
                    l.Recipient.FirstName,
                    l.Recipient.LastName,
                    l.Recipient.Email,
                    l.Recipient.Approved,
                    l.Recipient.Rejected,
                    l.Recipient.ActionedAt,
                    l.Recipient.IsInstanceAdmin,
                    l.Recipient.IsGlobalAdmin
                ),
                l.BakedOn,
                l.DeliveredOn
            ))
            .ToListAsync();
    }

    public async Task<LoafDto?> GetLoafByIdAsync(Guid loafId)
    {
        var loaf = await _dbContext.Loaves.AsNoTracking().FirstOrDefaultAsync(l => l.Id == loafId);

        if (loaf is null)
            return null;

        return new LoafDto(
            loaf.Id,
            new LoafTypeDto(
                loaf.Type.Id,
                loaf.Type.Name,
                loaf.Type.Ingredients,
                loaf.Type.PictureUrl
            ),
            loaf.Recipient == null ? null : new UserDto(
                loaf.Recipient.Id,
                loaf.Recipient.FirstName,
                loaf.Recipient.LastName,
                loaf.Recipient.Email,
                loaf.Recipient.Approved,
                loaf.Recipient.Rejected,
                loaf.Recipient.ActionedAt,
                loaf.Recipient.IsInstanceAdmin,
                loaf.Recipient.IsGlobalAdmin
            ),
            loaf.BakedOn,
            loaf.DeliveredOn
        );
    }

    public async Task UpdateLoafAsync(Guid id, UpdateLoafDto command)
    {
        var loaf = _dbContext.Loaves.AsNoTracking().FirstOrDefault(l => l.Id == id);

        if (loaf is null)
            throw new ArgumentException("Loaf id not found", nameof(id));

        var loafType = await _dbContext.LoafTypes.AsNoTracking().FirstOrDefaultAsync(lt => lt.Id == command.loafTypeId);

        if (loafType is null)
            throw new ArgumentException("Loaf type id not found");

        var recipient = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == command.recipientId);

        loaf.Update(loafType, recipient, command.bakedOn, command.deliveredOn);
        await _dbContext.SaveChangesAsync();
    }
}