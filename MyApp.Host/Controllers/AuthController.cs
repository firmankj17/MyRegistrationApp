using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Host.Data;
using MyApp.Host.Data.Features.Auth;
using MyApp.Contract.Features.Auth;
using System.Security.Cryptography;
using System.Text;

namespace MyApp.Host.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly MyAppDbContext _db;

    public AuthController(MyAppDbContext db)
    {
        _db = db;
    }

    private string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    [HttpPost("signup")]
    public async Task<AuthResponse> SignUp(SignUpRequest req)
    {
        if (await _db.Users.AnyAsync(x => x.Email == req.Email))
            return new AuthResponse { Success = false, Message = "Email already registered" };

        var user = new User
        {
            Email = req.Email,
            Password = HashPassword(req.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return new AuthResponse { Success = true, Message = "Registration successful" };
    }

    [HttpPost("login")]
    public async Task<AuthResponse> Login(LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == req.Email);
        if (user == null)
            return new AuthResponse { Success = false, Message = "Invalid email or password" };

        if (user.Password != HashPassword(req.Password))
            return new AuthResponse { Success = false, Message = "Invalid email or password" };

        return new AuthResponse { Success = true, Message = "Login successful" };
    }
}