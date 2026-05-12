namespace MyApp.Host.Data.Features.Biodatas;

public class WorkExperience
{
    public int Id { get; set; }
    public int BiodataId { get; set; }

    public string CompanyName { get; set; } = default!;
    public string Position { get; set; } = default!;
    public int StartYear { get; set; }
    public int EndYear { get; set; }

    public Biodata Biodata { get; set; } = default!;
}