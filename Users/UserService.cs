using Microsoft.EntityFrameworkCore;

public class UserService : IUserService
{
    private readonly LoaflineDbContext _dbContext;
    private readonly ILogger<UserService> _logger;

    public UserService(LoaflineDbContext dbContext, ILogger<UserService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto command)
    {
        var user = User.Create(command.FirstName, command.LastName, command.Email);

        await _dbContext.Users.AddAsync(user);
        await _dbContext.SaveChangesAsync();

        return new UserDto(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email,
            user.Approved,
            user.Rejected,
            user.ActionedAt,
            user.IsInstanceAdmin,
            user.IsGlobalAdmin
        );
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        return await _dbContext.Users
            .AsNoTracking()
            .Select(user => new UserDto(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.Approved,
                user.Rejected,
                user.ActionedAt,
                user.IsInstanceAdmin,
                user.IsGlobalAdmin
            ))
            .ToListAsync();
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid id)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
            return null;        
        return new UserDto(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email,
            user.Approved,
            user.Rejected,
            user.ActionedAt,
            user.IsInstanceAdmin,
            user.IsGlobalAdmin
        );
    }

    public async Task UpdateUserAsync(Guid id, UpdateUserDto command)
    {
        var userToUpdate = await _dbContext.Users.FindAsync(id);
        if (userToUpdate is null)
            throw new ArgumentNullException($"Invalid User Id.");
        userToUpdate.Update(command.FirstName, command.LastName, command.Email);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(Guid id)
    {
        var userToDelete = await _dbContext.Users.FindAsync(id);
        if (userToDelete != null)
        {
            _dbContext.Users.Remove(userToDelete);
            await _dbContext.SaveChangesAsync();
        }
    }
}