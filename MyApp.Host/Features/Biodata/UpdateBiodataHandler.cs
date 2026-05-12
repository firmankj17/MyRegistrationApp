using Microsoft.EntityFrameworkCore;
using MyApp.Host.Data;
using System.Security.Claims;
using MyApp.Contract.Features.Biodata;

namespace MyApp.Host.Features.Biodata;

public class UpdateBiodataHandler
{
    private readonly MyAppDbContext _db;

    public UpdateBiodataHandler(MyAppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> Handle(
        int id,
        BiodataRequest req,
        ClaimsPrincipal user,
        bool isAdmin)
    {
        var biodata = await _db.Biodatas
            .Include(x => x.Educations)
            .Include(x => x.Trainings)
            .Include(x => x.WorkExperiences)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (biodata == null)
            return false;

        biodata.FullName = req.FullName;
        biodata.PositionApplied = req.PositionApplied;
        biodata.KtpNumber = req.KtpNumber;
        biodata.Gender = req.Gender;
        biodata.Religion = req.Religion;
        biodata.BloodType = req.BloodType;
        biodata.MaritalStatus = req.MaritalStatus;
        biodata.KtpAddress = req.KtpAddress;
        biodata.CurrentAddress = req.CurrentAddress;
        biodata.Email = req.Email;
        biodata.PhoneNumber = req.PhoneNumber;
        biodata.EmergencyContact = req.EmergencyContact;
        biodata.PlaceOfBirth = req.PlaceOfBirth;
        biodata.DateOfBirth = req.DateOfBirth;

        /*
         * EDUCATIONS
         */
        _db.Educations.RemoveRange(biodata.Educations);

        biodata.Educations = req.Educations
            .Select(x => new Data.Features.Biodatas.Education
            {
                SchoolName = x.SchoolName,
                Major = x.Major,
                GraduationYear = x.GraduationYear
            })
            .ToList();

        /*
         * TRAININGS
         */
        _db.Trainings.RemoveRange(biodata.Trainings);

        biodata.Trainings = req.Trainings
            .Select(x => new Data.Features.Biodatas.Training
            {
                TrainingName = x.TrainingName,
                Organizer = x.Organizer,
                Year = x.Year
            })
            .ToList();

        /*
         * WORK EXPERIENCES
         */
        _db.WorkExperiences.RemoveRange(
            biodata.WorkExperiences);

        biodata.WorkExperiences = req.WorkExperiences
            .Select(x => new Data.Features.Biodatas.WorkExperience
            {
                CompanyName = x.CompanyName,
                Position = x.Position,
                StartYear = x.StartYear,
                EndYear = x.EndYear
            })
            .ToList();

        await _db.SaveChangesAsync();

        return true;
    }
}