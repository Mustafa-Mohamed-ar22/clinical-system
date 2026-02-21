using System;
using System.Collections.Generic;

namespace ophthalmology_Clinical_system_01.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalPatients { get; set; }
        public int TodayExaminations { get; set; }
        public int TotalDoctors { get; set; }
        public decimal TodayRevenue { get; set; }
        public List<RecentPatient>? RecentPatients { get; set; }
        public List<TodayExamination>? TodayExaminationsList { get; set; }
    }
}
