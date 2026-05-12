using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApp.Contract.Features.Auth;
using MyApp.Host.Data;

public static class LoginEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/login", async (
            LoginRequest req,
            MyAppDbContext db,
            JwtService jwt) =>
        {
            var user = await db.Users
                .FirstOrDefaultAsync(x => x.Email == req.Email);

            if (user == null)
            {
                return Results.Ok(new AuthResponse
                {
                    Success = false,
                    Message = "Invalid email or password"
                });
            }

            var hasher = new PasswordHasher<string>();

            var result = hasher.VerifyHashedPassword(
                req.Email,
                user.Password,
                req.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return Results.Ok(new AuthResponse
                {
                    Success = false,
                    Message = "Invalid email or password"
                });
            }

           var token = jwt.GenerateToken(user);

            return Results.Ok(new AuthResponse
            {
                Success = true,
                Message = "Login successful",
                Token = token
            });
        });
    }
}