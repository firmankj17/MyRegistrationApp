using Microsoft.EntityFrameworkCore;
using MyApp.Host.Data;
using System.Security.Claims;

namespace MyApp.Host.Features.Biodata;

public class GetBiodataHandler
{
    private readonly MyAppDbContext _db;

    public GetBiodataHandler(MyAppDbContext db)
    {
        _db = db;
    }

    public async Task<object> Handle(ClaimsPrincipal user)
    {
        var email =
            user.FindFirst(ClaimTypes.Email)?.Value;

        var role =
            user.FindFirst(ClaimTypes.Role)?.Value;

        if (string.IsNullOrEmpty(email))
        {
            return new List<object>();
        }

        var currentUser = await _db.Users
            .FirstOrDefaultAsync(x => x.Email == email);

        if (currentUser == null)
        {
            return new List<object>();
        }

        // =========================
        // ADMIN = SEMUA DATA
        // =========================
        if (role == "Admin")
        {
            return await _db.Biodatas
                .Select(x => new
                {
                    x.Id,
                    x.FullName,
                    x.PlaceOfBirth,
                    x.DateOfBirth,
                    x.PositionApplied,

                    LastEducation =
                        x.Educations
                        .OrderByDescending(e => e.GraduationYear)
                        .Select(e => e.SchoolName)
                        .FirstOrDefault()
                })
                .ToListAsync();
        }

        // =========================
        // USER = DATA SENDIRI
        // =========================
        if (role == "User")
        {
            return await _db.Biodatas
                .Where(x => x.UserId == currentUser.Id)
                .Select(x => new
                {
                    x.Id,
                    x.FullName,
                    x.PlaceOfBirth,
                    x.DateOfBirth,
                    x.PositionApplied,

                    LastEducation =
                        x.Educations
                        .OrderByDescending(e => e.GraduationYear)
                        .Select(e => e.SchoolName)
                        .FirstOrDefault()
                })
                .ToListAsync();
        }

        return new List<object>();
    }
}