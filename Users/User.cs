using System.ComponentModel.DataAnnotations;

public sealed class User : EntityBase
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool Approved { get; set; } = false;
    public bool Rejected { get; set; } = false;
    public DateTime? ActionedAt { get; set; }
    public bool IsInstanceAdmin { get; set; } = false;
    public bool IsGlobalAdmin { get; set; } = false;

    private User() { }

    public static User Create(string firstName, string lastName, string email)
    {
        ValidateInputs(firstName, lastName, email);
        return new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email
        };
    }


    public void Update(string firstName, string lastName, string email)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        UpdateLastModified();
    }


    private static void ValidateInputs(string firstName, string lastName, string email)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty.", nameof(lastName));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));
        if (!new EmailAddressAttribute().IsValid(email))
            throw new ArgumentException("Email format is invalid.", nameof(email));
    }
}