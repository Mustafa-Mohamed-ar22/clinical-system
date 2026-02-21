using System.ComponentModel.DataAnnotations;

namespace ophthalmology_Clinical_system_01.Views.ModelViews
{
    public class PatientWithBasicExamData
    {
        public int PatientId { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public int Age { get; set; }

        public string? ContactInfo { get; set; }

        public string? History { get; set; }

        public string? Complain { get; set; }
    }
}
