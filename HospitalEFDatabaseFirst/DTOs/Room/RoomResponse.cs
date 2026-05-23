using HospitalEFDatabaseFirst.DTOs.Ward;

namespace HospitalEFDatabaseFirst.DTOs.Room;

public class RoomResponse
{
    public string Id { get; set; } = string.Empty;
    public bool HasTv { get; set; }
    public WardResponse Ward { get; set; } = null!;
}