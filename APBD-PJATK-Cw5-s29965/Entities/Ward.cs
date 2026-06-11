using System;
using System.Collections.Generic;

namespace APBD_PJATK_Cw5_s29965.Entities;

public partial class Ward
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<Admission> Admissions { get; set; } = new List<Admission>();

    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}
