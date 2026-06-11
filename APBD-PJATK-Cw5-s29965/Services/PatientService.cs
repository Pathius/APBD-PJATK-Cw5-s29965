using Microsoft.EntityFrameworkCore;
using APBD_PJATK_Cw5_s29965.DTOs;
using APBD_PJATK_Cw5_s29965.Entities;

namespace APBD_PJATK_Cw5_s29965.Services;

public class PatientService : IPatientService
{
    private readonly HospitalDbContext _context;

    public PatientService(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PatientResponseDto>> GetPatients(string? search)
    {
        var patientQuery = _context.Patients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            patientQuery = patientQuery.Where(patient => EF.Functions.Like(patient.FirstName, $"%{search}%") || EF.Functions.Like(patient.LastName, $"%{search}%"));
        }

        var patients = await patientQuery
            .Select(patient => new PatientResponseDto
            {
                Pesel = patient.Pesel,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Age = patient.Age,
                Sex = patient.Sex ? "Male" : "Female",
                Admissions = patient.Admissions
                    .Select(admission => new AdmissionResponseDto
                    {
                        Id = admission.Id,
                        AdmissionDate = admission.AdmissionDate,
                        DischargeDate = admission.DischargeDate,
                        Ward = new WardResponseDto
                        {
                            Id = admission.Ward.Id,
                            Name = admission.Ward.Name,
                            Description = admission.Ward.Description
                        }
                    })
                    .ToList(),
                BedAssignments = patient.BedAssignments
                    .Select(bedAssignment => new BedAssignmentResponseDto
                    {
                        Id = bedAssignment.Id,
                        From = bedAssignment.From,
                        To = bedAssignment.To,
                        Bed = new BedResponseDto
                        {
                            Id = bedAssignment.Bed.Id,
                            BedType = new BedTypeResponseDto
                            {
                                Id = bedAssignment.Bed.BedType.Id,
                                Name = bedAssignment.Bed.BedType.Name,
                                Description = bedAssignment.Bed.BedType.Description
                            },
                            Room = new RoomResponseDto
                            {
                                Id = bedAssignment.Bed.Room.Id,
                                HasTv = bedAssignment.Bed.Room.HasTv,
                                Ward = new WardResponseDto
                                {
                                    Id = bedAssignment.Bed.Room.Ward.Id,
                                    Name = bedAssignment.Bed.Room.Ward.Name,
                                    Description = bedAssignment.Bed.Room.Ward.Description
                                }
                            }
                        }
                    })
                    .ToList()
            })
            .ToListAsync();

        return patients;
    }

    public async Task<CreatedBedAssignmentResponseDto> CreateBedAssignment(
        string pesel,
        CreateBedAssignmentRequestDto dto)
    {
        var from = dto.From!.Value;

        if (dto.To.HasValue && dto.To.Value <= from)
            throw new ArgumentException("'To' date must be later than 'From' date");

        var patientExists = await _context.Patients.AnyAsync(patient => patient.Pesel == pesel);

        if (!patientExists)
            throw new KeyNotFoundException($"Patient with PESEL '{pesel}' does not exist");

        var ward = await _context.Wards.FirstOrDefaultAsync(ward => ward.Name == dto.Ward);

        if (ward == null)
            throw new KeyNotFoundException($"Ward named '{dto.Ward}' does not exist");

        var bedType = await _context.BedTypes.FirstOrDefaultAsync(bedType => bedType.Name == dto.BedType);

        if (bedType == null)
            throw new KeyNotFoundException($"Bed type named '{dto.BedType}' does not exist");

        var availableBed = await _context.Beds
            .Where(bed => bed.BedTypeId == bedType.Id && bed.Room.WardId == ward.Id)
            .Where(bed => !bed.BedAssignments.Any(assignment => (dto.To == null || assignment.From < dto.To) && (assignment.To == null || assignment.To > from)))
            .OrderBy(bed => bed.Id)
            .FirstOrDefaultAsync();

        if (availableBed == null)
            throw new KeyNotFoundException(
                $"No available bed of type '{dto.BedType}' in ward '{dto.Ward}' in the requested period");

        var bedAssignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = availableBed.Id,
            From = from,
            To = dto.To
        };

        await _context.BedAssignments.AddAsync(bedAssignment);
        await _context.SaveChangesAsync();

        return new CreatedBedAssignmentResponseDto
        {
            Id = bedAssignment.Id,
            PatientPesel = bedAssignment.PatientPesel,
            BedId = availableBed.Id,
            RoomId = availableBed.RoomId,
            BedType = bedType.Name,
            Ward = ward.Name,
            From = bedAssignment.From,
            To = bedAssignment.To
        };
    }
}
