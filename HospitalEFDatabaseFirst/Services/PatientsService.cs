using System.Runtime.InteropServices.JavaScript;
using System.Runtime.InteropServices.ObjectiveC;
using HospitalEFDatabaseFirst.DTOs.Admission;
using HospitalEFDatabaseFirst.DTOs.Bed;
using HospitalEFDatabaseFirst.DTOs.Patient;
using HospitalEFDatabaseFirst.DTOs.Room;
using HospitalEFDatabaseFirst.DTOs.Ward;
using HospitalEFDatabaseFirst.Exceptions;
using HospitalEFDatabaseFirst.Infrastructure;
using HospitalEFDatabaseFirst.Models;
using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.EntityFrameworkCore;

namespace HospitalEFDatabaseFirst.Services;

public class PatientsService(MasterContext ctx) : IPatientsService
{
    public async Task<IEnumerable<PatResponse>> GetAllAsync(string? search)
    {
        return await ctx.Patients
            .Where(p => p.FirstName.Contains($"{search}") || p.LastName.Contains($"{search}"))
            .Select(p => new PatResponse
        {
            Pesel = p.Pesel,
            FirstName = p.FirstName,
            LastName = p.LastName,
            Age = p.Age,
            Sex = p.Sex ? "Male" : "Female",
            Admissions = p.Admissions.Select(a => new AdmissResponse
            {
                Id = a.Id,
                AdmissionDate = a.AdmissionDate,
                DischargeDate = a.DischargeDate,
                Ward = new WardResponse
                {
                    Id = a.WardId,
                    Name = a.Ward.Name,
                    Description = a.Ward.Description
                }
            }).ToList(),

            BedAssignments = p.BedAssignments.Select(ass => new BedAssignResponse
            {
                Id = ass.Id,
                From = ass.From,
                To = ass.To,
                Bed = new BedResponse
                {
                    Id = ass.BedId,
                    BedType = new BedTypeResponse
                    {
                        Id = ass.Bed.BedTypeId,
                        Name = ass.Bed.BedType.Name,
                        Description = ass.Bed.BedType.Description
                    },
                    Room = new RoomResponse
                    {
                        Id = ass.Bed.RoomId,
                        HasTv = ass.Bed.Room.HasTv,
                        Ward = new WardResponse
                        {
                            Id = ass.Bed.Room.WardId,
                            Name = ass.Bed.Room.Ward.Name,
                            Description = ass.Bed.Room.Ward.Description
                        }
                    }
                }
            }).ToList()

        }).ToListAsync();
    }

    public async Task AddBedAssignAsync(string pesel, CreateBedAssign dto)
    {
        object? checkPat = await ctx.Patients.Where(p => p.Pesel == pesel).FirstOrDefaultAsync();
        if (checkPat == null)
        {
            throw new NotFoundException($"Patient with pesel {pesel} not found");
        }
        
        /*
         * Important situation related to dates!
         * Example:
         * From: 2026-05-20T14:00:00
         * To: 2026-05-30T10:00:00
         *
         * FromNew: 2026-05-15T14:00:00
         * ToNew: null
         *
         * Then I suppose, that a new bed assignment IS NOT allowed to be reserved (inserted into database)
         * because we don't know when null "To" date will end.
         */
        
        
        //Here FirstOrDefaultAsync gives 0 as default value of bed type id. I thought null...
        //The same with Ward and overlapBedId
        int bedTypeId = await ctx.BedTypes.Where(bt => bt.Name == dto.BedType)
            .Select(x => x.Id).FirstOrDefaultAsync();
        
        Console.WriteLine("From" + dto.From);
        Console.WriteLine("To" + dto.To);
        Console.WriteLine("Bed type:" + dto.BedType);
        Console.WriteLine("Bed type id:" + bedTypeId);
        Console.WriteLine("Ward" + dto.Ward);

        if (bedTypeId == 0)
        {
            throw new NotFoundException($"There is no such bed type as {dto.BedType}");
        }

        int wardId = await ctx.Wards.Where(w => w.Name == dto.Ward).Select(w => w.Id).FirstOrDefaultAsync();
        
        if (wardId == 0)
        {
            throw new NotFoundException($"There is no such ward as {dto.Ward}");
        }
        
        //Searching for available beds
        List<int> bedsIds = await ctx.Beds.Where(b => b.BedTypeId == bedTypeId && b.Room.WardId == wardId)
            .Select(b => b.Id).ToListAsync();

        int? neededBedId = null;
            
        foreach (int bedId in bedsIds)
        {
            //Here I will check if a bed reservation does not overlap with any other reserved bed in time. 

            var bedTimes = await
                ctx.BedAssignments.Where(ass => ass.BedId == bedId)
                    .Select(b => new
                    {
                        Id = bedId,
                        From = b.From,
                        To = b.To
                    }).ToListAsync();

                 int overlapBedId = bedTimes
                .Where(bt => Overlap(bt.From, bt.To, dto.From, dto.To)).Select(bt => bt.Id)
                .FirstOrDefault();

            if (overlapBedId == 0)
            {
                neededBedId = bedId;
                break;
            }
            
        }

        if (neededBedId is null)
        {
            throw new NotFoundException(
                $"All beds of type {dto.BedType} located in ward {dto.Ward} are reserved at the given date");
        }

        var newBedAssign = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = (int)neededBedId,
            From = dto.From,
            To = dto.To
        };

        await ctx.BedAssignments.AddAsync(newBedAssign);
        await ctx.SaveChangesAsync();
    }


    public bool Overlap(DateTime from1, DateTime? to1, DateTime from2, DateTime? to2)
    {
        to1 = to1 ?? DateTime.MaxValue;
        to2 = to2 ?? DateTime.MaxValue;

        return !(DateTime.Compare(from1, (DateTime)to2) > 0 || DateTime.Compare((DateTime)to1, from2)< 0);
    }

}