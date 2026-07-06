public record UserDto(
    Guid Id, 
    string FirstName, 
    string LastName, 
    string Email, 
    bool Approved, 
    bool Rejected, 
    DateTime? ActionedAt, 
    bool IsInstanceAdmin, 
    bool IsGlobalAdmin
);