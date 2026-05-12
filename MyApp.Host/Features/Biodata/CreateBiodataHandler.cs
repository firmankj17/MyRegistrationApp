using MyApp.Host.Data;
using MyApp.Host.Data.Features.Biodatas;
using MyApp.Contract.Features.Biodata;

namespace MyApp.Host.Features.Biodata;

public class CreateBiodataHandler
{
    private readonly MyAppDbContext _db;

    public CreateBiodataHandler(MyAppDbContext db)
    {
        _db = db;
    }

    public async Task<BiodataResponse> Handle(
        BiodataRequest req,
        int userId
    )
    {
        var biodata = new MyApp.Host.Data.Features.Biodatas.Biodata
        {
            UserId = userId,

            FullName = req.FullName,
            PositionApplied = req.PositionApplied,

            KtpNumber = req.KtpNumber,
            Gender = req.Gender,
            Religion = req.Religion,
            BloodType = req.BloodType,
            MaritalStatus = req.MaritalStatus,
            KtpAddress = req.KtpAddress,
            CurrentAddress = req.CurrentAddress,
            Email = req.Email,
            PhoneNumber = req.PhoneNumber,
            EmergencyContact = req.EmergencyContact,
            PlaceOfBirth = req.PlaceOfBirth,
            DateOfBirth = req.DateOfBirth,

            Educations = req.Educations.Select(x => new Education
            {
                SchoolName = x.SchoolName,
                Major = x.Major,
                GraduationYear = x.GraduationYear
            }).ToList(),

            Trainings = req.Trainings.Select(x => new Training
            {
                TrainingName = x.TrainingName,
                Organizer = x.Organizer,
                Year = x.Year
            }).ToList(),

            WorkExperiences = req.WorkExperiences.Select(x => new WorkExperience
            {
                CompanyName = x.CompanyName,
                Position = x.Position,
                StartYear = x.StartYear,
                EndYear = x.EndYear
            }).ToList()
        };

        _db.Biodatas.Add(biodata);

        await _db.SaveChangesAsync();

        return new BiodataResponse
        {
            Success = true,
            Message = "Biodata berhasil disimpan"
        };
    }
}