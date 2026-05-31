using cwiczenie8.DTOs;
using cwiczenie8.DTOs.task1;
using cwiczenie8.DTOs.task2;
using cwiczenie8.Models;
using cwiczenie8.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace cwiczenie8.Service;

public class PatientService : IPatientService
{
    private readonly MasterContext _context;

    public PatientService(MasterContext context)
    {
        _context = context;
    }

    public async Task<List<PatientDto>> GetPatientsAsync(string? search)
    {
        var query = _context.Patients
            .Include(p => p.Admissions).ThenInclude(a => a.Ward)
            .Include(p => p.BedAssignments).ThenInclude(ba => ba.Bed).ThenInclude(b => b.BedType)
            .Include(p => p.BedAssignments).ThenInclude(ba => ba.Bed).ThenInclude(b => b.Room).ThenInclude(r => r.Ward)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(p =>
                EF.Functions.Like(p.FirstName, $"%{search}%") ||
                EF.Functions.Like(p.LastName, $"%{search}%"));

        var patients = await query.ToListAsync();

        return patients.Select(p => new PatientDto
        {
            Pesel = p.Pesel,
            FirstName = p.FirstName,
            LastName = p.LastName,
            Age = p.Age,
            Sex = p.Sex == true ? "Male" : "Female",
            Admissions = p.Admissions.Select(a => new AdmissionDto
            {
                Id = a.Id,
                AdmissionDate = a.AdmissionDate,
                DischargeDate = a.DischargeDate,
                Ward = new WardDto { Id = a.Ward.Id, Name = a.Ward.Name, Description = a.Ward.Description }
            }).ToList(),
            BedAssignments = p.BedAssignments.Select(ba => new BedAssignmentDto
            {
                Id = ba.Id,
                From = ba.From,
                To = ba.To,
                Bed = new BedDto
                {
                    Id = ba.Bed.Id,
                    BedType = new BedTypeDto { Id = ba.Bed.BedType.Id, Name = ba.Bed.BedType.Name, Description = ba.Bed.BedType.Description },
                    Room = new RoomDto
                    {
                        Id = ba.Bed.Room.Id,
                        HasTv = ba.Bed.Room.HasTv,
                        Ward = new WardDto { Id = ba.Bed.Room.Ward.Id, Name = ba.Bed.Room.Ward.Name, Description = ba.Bed.Room.Ward.Description }
                    }
                }
            }).ToList()
        }).ToList();
    }

    public async Task<BedAssignment> AssignBedAsync(string pesel, BedAssignmentRequestDto request)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.Pesel == pesel);
        if (patient == null)
            throw new NotFoundException("patient with PESEL does not exist.");

        var ward = await _context.Wards
            .FirstOrDefaultAsync(w => w.Name == request.Ward);
        if (ward == null)
            throw new NotFoundException($"ward '{request.Ward}' does not exist.");

        var bedType = await _context.BedTypes
            .FirstOrDefaultAsync(bt => bt.Name == request.BedType);
        if (bedType == null)
            throw new NotFoundException($"bed type '{request.BedType}' does not exist.");

        var availableBed = await _context.Beds
            .Where(b =>
                b.BedTypeId == bedType.Id &&
                b.Room.WardId == ward.Id &&
                !b.BedAssignments.Any(ba =>
                    ba.From < (request.To ?? DateTime.MaxValue) &&
                    (ba.To == null || ba.To > request.From)))
            .FirstOrDefaultAsync();
        if (availableBed == null)
            throw new NotFoundException($"no bed of type '{request.BedType}' in ward '{request.Ward}' for the given time period.");

        var bedAssignment = new BedAssignment
        {
            PatientPesel = patient.Pesel,
            BedId = availableBed.Id,
            From = request.From,
            To = request.To
        };

        await _context.BedAssignments.AddAsync(bedAssignment);
        await _context.SaveChangesAsync();

        return bedAssignment;
    }
}