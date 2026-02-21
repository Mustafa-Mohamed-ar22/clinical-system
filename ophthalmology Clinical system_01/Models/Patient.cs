using ophthalmology_Clinical_system_01.Entities;
using System;
using System.Collections.Generic;

namespace ophthalmology_Clinical_system_01.Models;

public partial class Patient
{
    public int PatientId { get; set; }

    public string Name { get; set; } = null!;

    public int Age { get; set; }

    public string? ContactInfo { get; set; }

    public virtual ICollection<Examination> Examinations { get; set; } = new List<Examination>();
}
