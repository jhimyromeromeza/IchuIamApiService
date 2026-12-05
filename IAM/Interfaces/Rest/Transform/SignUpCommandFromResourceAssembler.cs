using IamServiceApi.IAM.Domain.Model.Commands;
using IamServiceApi.IAM.Interfaces.Rest.Resources;

namespace IamServiceApi.IAM.Interfaces.Rest.Transform;

public static class SignUpCommandFromResourceAssembler
{
    public static SignUpCommand ToCommandFromResource(SignUpResource resource)
    {
        return new SignUpCommand(
            resource.Email,
            resource.Password
            );
    }
}