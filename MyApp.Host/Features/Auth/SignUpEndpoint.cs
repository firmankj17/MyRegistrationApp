using MyApp.Contract.Features.Auth;
using MyApp.Host.Data;

namespace MyApp.Host.Features.Auth;

public static class AuthEndpoint
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/auth/signup", async (SignUpRequest req, MyAppDbContext db) =>
        {
            var handler = new SignUpHandler(db);
            var result = await handler.Handle(req);
            return Results.Ok(result);
        });
    }
}