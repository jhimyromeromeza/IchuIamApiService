using System.Runtime.CompilerServices;

namespace IamServiceApi.IAM.Interfaces.Rest.Resources;

public record SignUpResource(
    string Email,
    string ConfirmEmail,
    string Password
    );