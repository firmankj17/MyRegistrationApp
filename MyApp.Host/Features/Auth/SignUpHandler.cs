using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using MyApp.Contract.Features.Auth;
using MyApp.Host.Data;

namespace MyApp.Host.Features.Auth;

public class SignUpHandler
{
    private readonly MyAppDbContext _db;
    private readonly PasswordHasher<string> _hasher = new();

    public SignUpHandler(MyAppDbContext db)
    {
        _db = db;
    }

    public async Task<AuthResponse> Handle(SignUpRequest request)
    {
        var exists = await _db.Users.AnyAsync(u => u.Email == request.Email);
        if (exists)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Email sudah digunakan."
            };
        }

        var hashedPassword = _hasher.HashPassword(request.Email, request.Password);

        var user = new MyApp.Host.Data.Features.Auth.User
        {
            Email = request.Email,
            Password = hashedPassword
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return new AuthResponse
        {
            Success = true,
            Message = "Pendaftaran berhasil."
        };
    }
}