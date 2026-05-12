using Microsoft.EntityFrameworkCore;
using MyApp.Host.Data;
using System.Security.Claims;

namespace MyApp.Host.Features.Biodata;

public class GetDetailBiodataHandler
{
    private readonly MyAppDbContext _db;

    public GetDetailBiodataHandler(MyAppDbContext db)
    {
        _db = db;
    }

    public async Task<object?> Handle(
        int id,
        ClaimsPrincipal user,
        bool isAdmin)
    {
        return await _db.Biodatas
            .Include(x => x.Educations)
            .Include(x => x.Trainings)
            .Include(x => x.WorkExperiences)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}