using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using IamServiceApi.IAM.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;
//using usc_fc.API.IAM.Infrastructure.Persistence.EFC.Configuration;
//using usc_fc.API.Plans.Infrastructure.Persistence.EFC.Configuration;
//using usc_fc.API.Profiles.Infrastructure.Persistence.EFC.Configuration;
//using usc_fc.API.Subscriptions.Infrastructure.Persistence.EFC.Configuration;

namespace IamServiceApi.Shared.Infrastructure.Persistence.EFC.Configuration;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyIamConfiguration();
        //modelBuilder.ApplyProfileConfiguration();
        //modelBuilder.ApplyPlansConfiguration();
        //modelBuilder.ApplySubscriptionConfiguration();
        
        
        modelBuilder.UseSnakeCaseNamingConvention();
    }
}