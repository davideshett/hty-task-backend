namespace Auth.Domain.Contract;

public class AddContactDto
{
    public string FullName { get; set; }
    public string EmailAddress { get; set; }
    public string Surname { get; set; }
    public string FirstName { get; set; }
}