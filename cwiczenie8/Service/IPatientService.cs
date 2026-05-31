using cwiczenie8.DTOs;
using cwiczenie8.DTOs.task1;
using cwiczenie8.DTOs.task2;
using cwiczenie8.Models;

namespace cwiczenie8.Service;

public interface IPatientService
{
    Task<List<PatientDto>> GetPatientsAsync(string? search);
    Task<BedAssignment> AssignBedAsync(string pesel, BedAssignmentRequestDto request);
}