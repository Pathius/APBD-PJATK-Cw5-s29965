using APBD_PJATK_Cw5_s29965.DTOs;

namespace APBD_PJATK_Cw5_s29965.Services;

public interface IPatientService
{
    Task<IEnumerable<PatientResponseDto>> GetPatients(string? search);

    Task<CreatedBedAssignmentResponseDto> CreateBedAssignment(string pesel, CreateBedAssignmentRequestDto dto);
}
