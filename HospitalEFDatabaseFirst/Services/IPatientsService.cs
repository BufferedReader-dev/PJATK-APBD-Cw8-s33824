using HospitalEFDatabaseFirst.DTOs.Bed;
using HospitalEFDatabaseFirst.DTOs.Patient;

namespace HospitalEFDatabaseFirst.Services;

public interface IPatientsService
{
    public Task<IEnumerable<PatResponse>> GetAllAsync(string? search);

    public Task AddBedAssignAsync(string pesel, CreateBedAssign dto);
}