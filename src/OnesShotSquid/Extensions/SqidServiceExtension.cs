using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnesShotSqid.Exceptions;
using Sqids;

namespace OnesShotSqid.Extension;

public static class SqidServiceExtension
{
    public static IServiceCollection AddSqidService(this IServiceCollection services, IConfiguration configuration)
    {
        

        var sqIds = new SqidsEncoder<int>(new SqidsOptions
        {
            Alphabet = configuration["Sqids:Alphabet"]!,
            MinLength = configuration.GetValue<int>("Sqids:MinLength", 10)
        });

        services.AddSingleton(sqIds);

        services.AddExceptionHandler<SqidExceptionHandler>();
        return services;
    }
}