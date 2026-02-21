namespace ophthalmology_Clinical_system_01.Models.ViewModels
{
    public class PatientDataWillbeReported
    {
        public string Name { get; set; } = null!;

        public int Age { get; set; }

        public string? ContactInfo { get; set; }
        public DateOnly ExamDate { get; set; }

        public string? History { get; set; }

        public string? Complain { get; set; }
        public string? Decision { get; set; }
        public Tuple<string?,string?>? EyeSide { get; set; }

        public Tuple<decimal?, decimal?>? Va { get; set; }

        public Tuple<decimal?, decimal?>? Bcva { get; set; }

        public Tuple<decimal?, decimal?>? Cycloread1 { get; set; }

        public Tuple<decimal?, decimal?>? Cycloread2 { get; set; }

        public Tuple<decimal?, decimal?>? Cycloread3 { get; set; }

        public Tuple<decimal?, decimal?>? Gread1 { get; set; }

        public Tuple<decimal?, decimal?>? Gread2 { get; set; }

        public Tuple<decimal?, decimal?>? Gread3 { get; set; }

        public Tuple<decimal?, decimal?>? R1 { get; set; }

        public Tuple<decimal?, decimal?>? R2 { get; set; }

        public Tuple<decimal?, decimal?>? R3 { get; set; }

        public Tuple<string?, string?>? Lens { get; set; }

        public Tuple<string?, string?>? Fundus { get; set; }//comnon for 2 eye

        public Tuple<decimal?, decimal?>? Iop { get; set; }

        public Tuple<string?, string?>? Squint { get; set; }

        public Tuple<string?, string?>? Adnexa { get; set; }

        public Tuple<string?, string?>? Cornea { get; set; }

        public Tuple<string?,string?>? Prp { get; set; }//comnon for 2 eye

        public Tuple<string?, string?>? Ivi { get; set; }//comnon for 2 eye

        public Tuple<string?, string?>? Cat { get; set; }//comnon for 2 eye

        public Tuple<string?, string?>? Yag { get; set; }//comnon for 2 eye

        public Tuple<string?, string?>? PostSegmentRemarks { get; set; }
        public int id;
        
    }
}
