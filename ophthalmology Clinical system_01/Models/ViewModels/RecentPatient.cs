namespace ophthalmology_Clinical_system_01.Models.ViewModels
{
    public class RecentPatient
    {
        public int PatientId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public DateOnly? LastVisit { get; set; }
    }
}
