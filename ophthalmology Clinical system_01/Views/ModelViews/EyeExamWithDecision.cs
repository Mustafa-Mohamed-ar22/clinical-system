using ophthalmology_Clinical_system_01.Entities;

namespace ophthalmology_Clinical_system_01.Views.ModelViews
{
    public class EyeExamWithDecision
    {
        public int EyeExamId { get; set; }

        public string? EyeSide { get; set; }

        public decimal? Va { get; set; }

        public decimal? Bcva { get; set; }

        public decimal? Cycloread1 { get; set; }

        public decimal? Cycloread2 { get; set; }

        public decimal? Cycloread3 { get; set; }

        public decimal? Gread1 { get; set; }

        public decimal? Gread2 { get; set; }

        public decimal? Gread3 { get; set; }

        public decimal? R1 { get; set; }

        public decimal? R2 { get; set; }

        public decimal? R3 { get; set; }

        public string? Lens { get; set; }

        public string? Fundus { get; set; }

        public decimal? Iop { get; set; }

        public string? Squint { get; set; }

        public string? Adnexa { get; set; }

        public string? Cornea { get; set; }

        public string? Prp { get; set; }

        public string? Ivi { get; set; }

        public string? Cat { get; set; }

        public string? Yag { get; set; }

        public string? PostSegmentRemarks { get; set; }
        public Examination? examination { get; set; }
    }
}
