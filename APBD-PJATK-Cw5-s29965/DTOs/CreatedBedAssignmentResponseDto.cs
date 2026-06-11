namespace APBD_PJATK_Cw5_s29965.DTOs;

public class CreatedBedAssignmentResponseDto
{
    public int Id { get; set; }
    public string PatientPesel { get; set; } = null!;
    public int BedId { get; set; }
    public string RoomId { get; set; } = null!;
    public string BedType { get; set; } = null!;
    public string Ward { get; set; } = null!;
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
}
