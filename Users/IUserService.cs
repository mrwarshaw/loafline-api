public interface IUserService
{
    Task<UserDto> CreateUserAsync(CreateUserDto command);
    Task<UserDto?> GetUserByIdAsync(Guid id);
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task UpdateUserAsync(Guid id, UpdateUserDto command);
    Task DeleteUserAsync(Guid id);
}