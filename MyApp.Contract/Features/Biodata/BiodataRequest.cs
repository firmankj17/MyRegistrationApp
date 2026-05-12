namespace MyApp.Contract.Features.Biodata;

public class BiodataRequest
{
    public string FullName { get; set; } = default!;
    public string PositionApplied { get; set; } = default!;
    public string PlaceOfBirth { get; set; } = default!;
    public DateTime DateOfBirth { get; set; } = DateTime.Now;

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

    public List<EducationRequest> Educations { get; set; } = [];
    public List<TrainingRequest> Trainings { get; set; } = [];
    public List<WorkExperienceRequest> WorkExperiences { get; set; } = [];
}

public class EducationRequest
{
    public string SchoolName { get; set; } = default!;
    public string Major { get; set; } = default!;
    public int GraduationYear { get; set; }
}

public class TrainingRequest
{
    public string TrainingName { get; set; } = default!;
    public string Organizer { get; set; } = default!;
    public int Year { get; set; }
}

public class WorkExperienceRequest
{
    public string CompanyName { get; set; } = default!;
    public string Position { get; set; } = default!;
    public int StartYear { get; set; }
    public int EndYear { get; set; }
}