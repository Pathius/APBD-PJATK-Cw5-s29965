using System.ComponentModel.DataAnnotations;

namespace APBD_PJATK_Cw5_s29965.DTOs;

public class CreateBedAssignmentRequestDto
{
    [Required(ErrorMessage = "From date is required")]
    public DateTime? From { get; set; }

    public DateTime? To { get; set; }

    [Required(ErrorMessage = "Bed type name is required")]
    [StringLength(300, ErrorMessage = "Bed type name cannot exceed 300 characters")]
    public string BedType { get; set; } = null!;

    [Required(ErrorMessage = "Ward name is required")]
    [StringLength(300, ErrorMessage = "Ward name cannot exceed 300 characters")]
    public string Ward { get; set; } = null!;
}
