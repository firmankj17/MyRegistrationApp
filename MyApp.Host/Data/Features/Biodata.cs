namespace MyApp.Host.Data.Features.Biodatas;

public class Biodata
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public string FullName { get; set; } = default!;
    public DateTime DateOfBirth { get; set; }
    public string PlaceOfBirth { get; set; } = default!;
    public string PositionApplied { get; set; } = default!;

    public string KtpNumber { get; set; } = default!;
    public string Gender { get; set; } = default!;
    public string Religion { get; set; } = default!;
    public string BloodType { get; set; } = default!;
    public string MaritalStatus { get; set; } = default!;
    public string KtpAddress { get; set; } = default!;
    public string CurrentAddress { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string EmergencyContact { get; set; } = default!;

    public ICollection<Education> Educations { get; set; } = new List<Education>();
    public ICollection<Training> Trainings { get; set; } = new List<Training>();
    public ICollection<WorkExperience> WorkExperiences { get; set; } = new List<WorkExperience>();
}