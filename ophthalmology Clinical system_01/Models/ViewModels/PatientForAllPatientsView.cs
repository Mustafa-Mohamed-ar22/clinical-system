namespace ophthalmology_Clinical_system_01.Models.ViewModels
{
    public class PatientForAllPatientsView
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public DateOnly? VisitDate { get; set; }
        public string History { get; set; }
        public string Complain { get; set; }
        public string Decision { get; set; }
        public int PatientId { get; set; }
    }
}
