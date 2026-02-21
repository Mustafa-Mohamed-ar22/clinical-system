using ophthalmology_Clinical_system_01.Entities;
using System;
using System.Collections.Generic;

namespace ophthalmology_Clinical_system_01.Models;

public partial class Doctor
{
    public int DoctorId { get; set; }

    public string Name { get; set; } = null!;

    public decimal PriceOfExam { get; set; }

    public decimal PriceOfReExam { get; set; }

    public virtual ICollection<Examination> Examinations { get; set; } = new List<Examination>();
}
