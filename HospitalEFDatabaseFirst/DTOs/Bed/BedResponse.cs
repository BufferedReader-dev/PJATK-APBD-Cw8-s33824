using HospitalEFDatabaseFirst.DTOs.Room;

namespace HospitalEFDatabaseFirst.DTOs.Bed;

public class BedResponse
{
    public int Id { get; set; }
    public BedTypeResponse BedType { get; set; } = null!;
    public RoomResponse Room { get; set; } = null!;
}