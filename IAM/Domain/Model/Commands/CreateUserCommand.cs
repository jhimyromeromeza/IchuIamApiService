namespace IamServiceApi.IAM.Domain.Model.Commands;

public record CreateUserCommand(string Email, string PasswordHash);