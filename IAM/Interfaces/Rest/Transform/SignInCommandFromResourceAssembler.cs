using IamServiceApi.IAM.Domain.Model.Commands;
using IamServiceApi.IAM.Interfaces.Rest.Resources;

namespace IamServiceApi.IAM.Interfaces.Rest.Transform;

public static class SignInCommandFromResourceAssembler
{
    public static SignInCommand ToCommandFromResource(SignInResource signInResource)
    {
        return new SignInCommand(
            signInResource.Email,
            signInResource.Password
        );
    }
}