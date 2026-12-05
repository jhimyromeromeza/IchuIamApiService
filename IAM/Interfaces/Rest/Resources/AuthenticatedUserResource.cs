namespace IamServiceApi.IAM.Interfaces.Rest.Resources;

public record AuthenticatedUserResource(int Id, string Email, string Token);