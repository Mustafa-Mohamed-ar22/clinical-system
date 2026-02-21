using ophthalmology_Clinical_system_01.Entities;
using System;
using System.Collections.Generic;

namespace ophthalmology_Clinical_system_01.Models;

public partial class AssistantSalary
{
    public int SalaryId { get; set; }

    public int ExamId { get; set; }

    public decimal AssistantPercentage { get; set; }

    public decimal TotalFee { get; set; }

    public decimal? AssistantShare { get; set; }

    public virtual Examination Exam { get; set; } = null!;
}
