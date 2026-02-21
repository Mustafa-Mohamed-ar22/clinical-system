namespace ophthalmology_Clinical_system_01.Models.ViewModels
{
    public class TodayExamination
    {
        public int ExamId { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public DateOnly ExamTime { get; set; }
    }

}
