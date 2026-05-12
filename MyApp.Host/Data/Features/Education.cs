namespace MyApp.Host.Data.Features.Biodatas;

public class Education
{
    public int Id { get; set; }
    public int BiodataId { get; set; }

    public string SchoolName { get; set; } = default!;
    public string Major { get; set; } = default!;
    public int GraduationYear { get; set; }

    public Biodata Biodata { get; set; } = default!;
}