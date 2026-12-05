using IamServiceApi.IAM.Domain.Model.Commands;

namespace IamServiceApi.IAM.Domain.Model.Aggregates;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; }
    public string PasswordHash{ get; set; }

    protected User() {}

    public User(CreateUserCommand command)
    {
        this.Email = command.Email;
        this.PasswordHash = command.PasswordHash;
    }
    
}