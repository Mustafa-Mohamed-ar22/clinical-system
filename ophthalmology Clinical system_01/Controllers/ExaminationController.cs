using Microsoft.AspNetCore.Mvc;
using ophthalmology_Clinical_system_01.ContextFolder;
using ophthalmology_Clinical_system_01.Entities;
using ophthalmology_Clinical_system_01.Views.ModelViews;
namespace ophthalmology_Clinical_system_01.Controllers
{
    public class ExaminationController : Controller
    {
        private readonly AppDbContext _context;

        public ExaminationController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CreateAndSave(EyeExamWithDecision exam)
        {
            if (exam == null)
            {
                ViewBag.MessageError = "Invalid data submitted";
                return View();
            }

            EyeExam eye = new EyeExam
            {
                Va = exam.Va,
                Bcva = exam.Bcva,
                Cycloread1 = exam.Cycloread1,
                Cycloread2 = exam.Cycloread2,
                Cycloread3 = exam.Cycloread3,
                Gread1 = exam.Gread1,
                Gread2 = exam.Gread2,
                Gread3 = exam.Gread3,
                R1 = exam.R1,
                R2 = exam.R2,
                R3 = exam.R3,
                Lens = exam.Lens,
                Fundus = exam.Fundus,
                Iop = exam.Iop,
                Squint = exam.Squint,
                Adnexa = exam.Adnexa,
                Cornea = exam.Cornea,
                Prp = exam.Prp,
                Ivi = exam.Ivi,
                Cat = exam.Cat,
                Yag = exam.Yag,
                PostSegmentRemarks = exam.PostSegmentRemarks
            };

            _context.EyeExams.Add(eye);

            if (exam.examination != null)
            {
                var examToUpdate = _context.Examinations.FirstOrDefault(x => x.ExamId == exam.examination.ExamId);
                if (examToUpdate != null)
                {
                    examToUpdate.Decision = exam.examination.Decision;
                }
            }

            _context.SaveChanges();
            return View();
        }
    }
}