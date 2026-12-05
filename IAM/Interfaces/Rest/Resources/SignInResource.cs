namespace IamServiceApi.IAM.Interfaces.Rest.Resources;

public record SignInResource(
    string Email,
    string Password
    );