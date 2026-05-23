using HospitalEFDatabaseFirst.DTOs.Admission;
using HospitalEFDatabaseFirst.DTOs.Bed;

namespace HospitalEFDatabaseFirst.DTOs.Patient;

public class PatResponse
{
    public string Pesel { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int  Age { get; set; }
    public string Sex { get; set; } = string.Empty;
    public List<AdmissResponse> Admissions { get; set; } = new List<AdmissResponse>();
    public List<BedAssignResponse> BedAssignments { get; set; } = new List<BedAssignResponse>();
    

}