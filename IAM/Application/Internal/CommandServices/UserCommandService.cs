using IamServiceApi.IAM.Application.Internal.OutboundServices;
using IamServiceApi.IAM.Domain.Model.Aggregates;
using IamServiceApi.IAM.Domain.Model.Commands;
using IamServiceApi.IAM.Domain.Repositories;
using IamServiceApi.IAM.Domain.Services;
using IamServiceApi.IAM.Infrastructure.Messaging.Events;
using IamServiceApi.IAM.Infrastructure.Messaging.RabbitMQ;
using IamServiceApi.Shared.Domain.Repositories;
//using IamServiceApi.Subscriptions.Interfaces.ACL;

namespace IamServiceApi.IAM.Application.Internal.CommandServices;

public class UserCommandService(
    IUserRepository userRepository,
    IHashingService hashingService,
    ITokenService tokenService,
    IHttpContextAccessor httpContextAccessor,
    IUnitOfWork unitOfWork,
    RabbitMqPublisher rabbitMqPublisher
    //ISubscriptionsContextFacade subscriptionsContextFacade
    ): IUserCommandService
{
    public async Task<(User user, string token)> Handle(SignInCommand signInCommand)
    {
        var user = await userRepository.FindByEmailAsync(signInCommand.Email);
        if (user == null || !hashingService.VerifyPassword(signInCommand.Password, user.PasswordHash))
        {
            throw new Exception("invalid email or password");
        }

        var token = tokenService.GenerateToken(user);
        return (user, token);
        
    }

    public async Task Handle(SignUpCommand command)
    {
        if (userRepository.ExistsByEmail(command.Email))
            throw new Exception($"Email {command.Email} is already taken");

        var hashedPassword = hashingService.HashPassword(command.Password);
        var userCommand = new CreateUserCommand(command.Email, hashedPassword);
        var user = new User(userCommand);
        //crear Subscription
        //var subscription = await subscriptionsContextFacade.CreateSubscription(user.Id, null, null, null, null);
        
        try
        {
            await userRepository.AddAsync(user);
            await unitOfWork.CompleteAsync();
            var userRegisteredEvent = new UserRegisteredEvent(user.Id);
            await rabbitMqPublisher.PublishAsync("user.registered", userRegisteredEvent);
        }
        catch (Exception e)
        {
            throw new Exception($"An Error occurred while creating user: {e.Message}");
        }
    }

    public async Task<int?> Handle()
    {
        var token = httpContextAccessor.HttpContext?.Request.Cookies["access_token"];
        Console.WriteLine(token);
        if (token is null)
            throw new Exception($"An error occurred while validate session no exits token");
        var user = await tokenService.ValidateToken(token);
        if (user is null)
            throw new Exception("An error occured while validate session : Token invalid");
        return user;
    }
}