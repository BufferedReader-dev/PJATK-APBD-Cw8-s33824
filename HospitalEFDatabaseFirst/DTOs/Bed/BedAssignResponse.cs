namespace HospitalEFDatabaseFirst.DTOs.Bed;

public class BedAssignResponse
{
    public int Id { get; set; }
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
    public BedResponse Bed { get; set; } = null!;
}