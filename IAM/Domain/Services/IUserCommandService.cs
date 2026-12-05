using IamServiceApi.IAM.Domain.Model.Aggregates;
using IamServiceApi.IAM.Domain.Model.Commands;

namespace IamServiceApi.IAM.Domain.Services;

public interface IUserCommandService
{
    Task<(User user, string token)> Handle(SignInCommand signInCommand);
    Task Handle(SignUpCommand signUpCommand);

    Task<int?> Handle();
}