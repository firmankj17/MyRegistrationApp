namespace MyApp.Host.Data.Features.Biodatas;

public class Training
{
    public int Id { get; set; }
    public int BiodataId { get; set; }

    public string TrainingName { get; set; } = default!;
    public string Organizer { get; set; } = default!;
    public int Year { get; set; }

    public Biodata Biodata { get; set; } = default!;
}