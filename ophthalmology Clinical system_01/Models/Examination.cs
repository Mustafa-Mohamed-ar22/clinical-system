using ophthalmology_Clinical_system_01.Models;
using System;
using System.Collections.Generic;

namespace ophthalmology_Clinical_system_01.Entities;

public partial class Examination
{
    public int ExamId { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public DateOnly ExamDate { get; set; }

    public string? History { get; set; }

    public string? Complain { get; set; }

    public string? Decision { get; set; }

    public virtual ICollection<AssistantSalary> AssistantSalaries { get; set; } = new List<AssistantSalary>();

    public virtual Doctor Doctor { get; set; } = null!;

    public virtual ICollection<EyeExam> EyeExams { get; set; } = new List<EyeExam>();

    public virtual Patient Patient { get; set; } = null!;
}
