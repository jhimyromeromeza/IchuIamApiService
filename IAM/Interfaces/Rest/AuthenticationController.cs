using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using IamServiceApi.IAM.Domain.Services;
using IamServiceApi.IAM.Infrastructure.Pipeline.Middleware.Attributes;
using IamServiceApi.IAM.Interfaces.Rest.Resources;
using IamServiceApi.IAM.Interfaces.Rest.Transform;

namespace IamServiceApi.IAM.Interfaces.Rest;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class AuthenticationController(
    IUserCommandService userCommandService
    ): ControllerBase
{
    
    [HttpPost("sign-in")]
    [AllowAnonymous]
    public async Task<IActionResult> SignIn([FromBody] SignInResource signInResource)
    {
        var signInCommand = SignInCommandFromResourceAssembler.ToCommandFromResource(signInResource);
        var authenticatedUser = await userCommandService.Handle(signInCommand);
        var token = authenticatedUser.token;
        Response.Cookies.Append("access_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddHours(1)
        });
        
        var resource = AuthenticatedUserResourceFromEntityAssembler.ToResourceFromEntity(authenticatedUser.user, authenticatedUser.token);
        return Ok(resource);

    }

    [HttpPost("sign-up")]
    [AllowAnonymous]
    public async Task<IActionResult> SignUp([FromBody] SignUpResource resource)
    {
        if (resource.Email != resource.ConfirmEmail)
        {
            return BadRequest(new { message = "Email do no match"});
        }
        var signUpCommand = SignUpCommandFromResourceAssembler.ToCommandFromResource(resource);
        await userCommandService.Handle(signUpCommand);
        return Ok(new { message = "user created successfully" });
    }

    [HttpGet("validate-session")]
    [AllowAnonymous]
    public async Task<IActionResult> ValidateSession()
    {
        var user = await userCommandService.Handle();
        return Ok(user);
    }
    
}