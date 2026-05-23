using HospitalEFDatabaseFirst.DTOs.Ward;

namespace HospitalEFDatabaseFirst.DTOs.Admission;

public class AdmissResponse
{
    public int Id { get; set; }
    public DateTime AdmissionDate { get; set; }
    public DateTime? DischargeDate { get; set; }
    public WardResponse Ward { get; set; } = null!;

}