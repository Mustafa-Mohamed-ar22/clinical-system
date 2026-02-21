using Microsoft.AspNetCore.Mvc;
using ophthalmology_Clinical_system_01.ContextFolder;
using ophthalmology_Clinical_system_01.Entities;
using ophthalmology_Clinical_system_01.Models;
using ophthalmology_Clinical_system_01.Models.ViewModels;

namespace ophthalmology_Clinical_system_01.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext session;
        public ReportsController(AppDbContext session)
        {
            this.session = session;
        }
        public IActionResult GetPatientIDFromView(int id,string viewname)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("I reached to the correct controller and Id = " + id);

            Patient patient = session.Patients.FirstOrDefault(x=>x.PatientId == id)!;
            Console.WriteLine("After pateint");
            Examination examination = session.Examinations.FirstOrDefault(x=>x.PatientId==id)!;
            Console.WriteLine("After examnination");

            EyeExam Lefteye = session.EyeExams.FirstOrDefault(x => x.ExamId == id)!;
            Console.WriteLine("After left eye");

            EyeExam Righteye = session.EyeExams.FirstOrDefault(x => x.EyeExamId==Lefteye.EyeExamId+1)!;
            Console.WriteLine("After right pateint");
            PatientDataWillbeReported re = new PatientDataWillbeReported();
            re.Name = patient.Name;
            re.Age = patient.Age;
            re.ExamDate= examination.ExamDate;
            re.ContactInfo=patient.ContactInfo;
            re.History = examination.History;
            re.Complain= examination.Complain;
            re.Decision= examination.Decision;
            re.EyeSide= new Tuple<string?, string?>(Lefteye.EyeSide,Righteye.EyeSide);
            re.Va = new Tuple<decimal?, decimal?>(Lefteye.Va,Righteye.Va);
            re.Bcva = new Tuple<decimal?, decimal?>(Lefteye.Bcva,Righteye.Bcva);
            re.Cycloread1 = new Tuple<decimal?, decimal?>(Lefteye.Cycloread1,Righteye.Cycloread1);
            re.Cycloread2 = new Tuple<decimal?, decimal?>(Lefteye.Cycloread2,Righteye.Cycloread2);
            re.Cycloread3 = new Tuple<decimal?, decimal?>(Lefteye.Cycloread3,Righteye.Cycloread3);
            re.Gread1 = new Tuple<decimal?, decimal?>(Lefteye.Gread1 ,Righteye.Gread1);
            re.Gread2 = new Tuple<decimal?, decimal?>(Lefteye.Gread2 ,Righteye.Gread2);
            re.Gread3 = new Tuple<decimal?, decimal?>(Lefteye.Gread3 ,Righteye.Gread3);
            re.R1= new Tuple<decimal?, decimal?>(Lefteye.R1,Righteye.R1);
            re.R2= new Tuple<decimal?, decimal?>(Lefteye.R2,Righteye.R2);
            re.R3= new Tuple<decimal?, decimal?>(Lefteye.R3,Righteye.R3);
            re.Iop = new Tuple<decimal?, decimal?>(Lefteye.Iop ,Righteye.Iop);
            re.Lens = new Tuple<string?, string?>(Lefteye.Lens ,Righteye.Lens);
            re.Cornea= new Tuple<string?, string?>(Lefteye.Cornea,Righteye.Cornea);
            re.Adnexa= new Tuple<string?, string?>(Lefteye.Adnexa,Righteye.Adnexa);
            re.Fundus= new Tuple<string?, string?>(Lefteye.Fundus,Righteye.Fundus);
            re.Squint = new Tuple<string?, string?>(Lefteye.Squint,Righteye.Squint);
            re.PostSegmentRemarks = new Tuple<string?, string?>(Lefteye.PostSegmentRemarks, Righteye.PostSegmentRemarks);
            re.Prp = new Tuple<string?, string?>(Lefteye.Prp,Righteye.Prp);
            re.Ivi= new Tuple<string?, string?>(Lefteye.Ivi,Righteye.Ivi);
            re.Cat= new Tuple<string?, string?>(Lefteye.Cat,Righteye.Cat);
            re.Yag= new Tuple<string?, string?>(Lefteye.Yag,Righteye.Yag);
            re.id = id;
            if(viewname!=null )
            {
                TempData["PatientAge"] = patient.Age;
                TempData["PatientName"] = patient.Name;
                return View("EditView",re);
            }
            return View("GoToViewReport", re);

        } 
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult daily1()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);
            List<Patient> TodayPatients  = session.Examinations.Where(x=>x.ExamDate==today).Select(x=>x.Patient).ToList();
            return View("DailyReport",TodayPatients);
        }
        public IActionResult month1()
        {
            DateOnly currentMonth = DateOnly.FromDateTime(DateTime.Now);

            List<MonthlyReportEntry> monthlyData = session.Examinations
                .Where(x => x.ExamDate.Month == currentMonth.Month && x.ExamDate.Year == currentMonth.Year)
                .GroupBy(x => x.ExamDate)
                .Select(g => new MonthlyReportEntry
                {
                    Date = g.Key,
                    PatientCount = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToList();

            return View("MonthlyReport", monthlyData);
        }
    }
}