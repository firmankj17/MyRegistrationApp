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
        var data = await _db.Biodatas
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.PositionApplied,
                x.FullName,
                x.KtpNumber,
                x.PlaceOfBirth,
                x.DateOfBirth,
                x.Gender,
                x.Religion,
                x.BloodType,
                x.MaritalStatus,
                x.KtpAddress,
                x.CurrentAddress,
                x.Email,
                x.PhoneNumber,
                x.EmergencyContact,

                Educations = x.Educations
                    .Select(e => new
                    {
                        e.Id,
                        e.SchoolName,
                        e.Major,
                        e.GraduationYear
                    })
                    .ToList(),

                Trainings = x.Trainings
                    .Select(t => new
                    {
                        t.Id,
                        t.TrainingName,
                        t.Organizer,
                        t.Year
                    })
                    .ToList(),

                WorkExperiences = x.WorkExperiences
                    .Select(w => new
                    {
                        w.Id,
                        w.CompanyName,
                        w.Position,
                        w.StartYear,
                        w.EndYear
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        return data;
    }
}