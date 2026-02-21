using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ophthalmology_Clinical_system_01.ContextFolder;
using ophthalmology_Clinical_system_01.Entities;
using ophthalmology_Clinical_system_01.Models;
using ophthalmology_Clinical_system_01.Models.ViewModels;
using ophthalmology_Clinical_system_01.Views.ModelViews;

namespace ophthalmology_Clinical_system_01.Controllers
{
    public class PatientController : Controller
    {
        private readonly AppDbContext _context;

        public PatientController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult GoToPage1()
        {
            return View("PatientAdd");
        }
        [HttpGet]
        public IActionResult SearchPatients(string searchTerm)
        {
            var patients = string.IsNullOrEmpty(searchTerm)
                ? _context.Patients.ToList() 
                : _context.Patients.Where(p => p.Name.Contains(searchTerm) ||
                                               p.ContactInfo.Contains(searchTerm)).ToList();
            return View("SearchPatients",patients);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePatientAndSave(PatientWithBasicExamData patient)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.MessageSuccess = "Name and Age are required to save the patient correctly";
                return View("PatientAdd", patient);
            }
            var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Patient p = new Patient
                {
                    Name = patient.Name,
                    ContactInfo = patient.ContactInfo,
                    Age = patient.Age
                };
                _context.Patients.Add(p);
                await _context.SaveChangesAsync();
                Examination e = new Examination
                {
                    Complain = patient.Complain,
                    History = patient.History,
                    PatientId = p.PatientId ,
                    DoctorId=1
                };
                _context.Examinations.Add(e);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                // Store patient info in TempData for the second page
                TempData["PatientName"] = p.Name;
                TempData["PatientAge"] = p.Age;
                TempData["ExamId"] = e.ExamId;

                var eyeExamModel = new EyeExamWithDecision
                {
                    examination = e  
                };

                return View("SecondAddPage", eyeExamModel);
            }
            catch
            {
                await transaction.RollbackAsync();
                ViewBag.MessageSuccess = "Error saving data. Please try again.";
                return View("PatientAdd", patient);
            }
        }

        //public async Task<IActionResult> Index()
        //{
        //    var patients = await _context.Patients.ToListAsync();
        //    var newpatien = _context.Patients.Select(x => new
        //    {
        //        Name = x.Name,
        //        Age = x.Age,
        //        VisitDate = _context.Examinations.FirstOrDefault(e=>e.PatientId==x.PatientId).ExamDate,
        //        History = _context.Examinations.FirstOrDefault(e=>e.PatientId==x.PatientId).History,
        //        Complain = _context.Examinations.FirstOrDefault(e => e.PatientId == x.PatientId).Complain,
        //        Decision= _context.Examinations.FirstOrDefault(e => e.PatientId == x.PatientId).Decision
        //    });

        //    return View("AllPatients",);
        //}
        public async Task<IActionResult> AllPatients()
        {
            var patients = await _context.Patients
                .Select(x => new
                {
                    x.PatientId,
                    x.Name,
                    x.Age,
                    Examination = _context.Examinations
                        .Where(e => e.PatientId == x.PatientId)
                        .OrderByDescending(e => e.ExamDate)
                        .FirstOrDefault()
                })
                .ToListAsync();

            var model = patients.Select(x => new PatientForAllPatientsView
            {
                PatientId = x.PatientId,
                Name = x.Name,
                Age = x.Age,
                VisitDate = x.Examination?.ExamDate,
                History = x.Examination?.History ?? "Not Available",
                Complain = x.Examination?.Complain ?? "Not Available",
                Decision = x.Examination?.Decision ?? "Not Available"
            }).ToList();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveEyeExam(EyeExamWithDecision model, int id,
            decimal? LeftVa, decimal? LeftBcva, decimal? LeftIop,
            decimal? LeftCycloread1, decimal? LeftCycloread2, decimal? LeftCycloread3,
            string LeftLens, string LeftCornea, string LeftAdnexa,
            decimal? GLeftread1 , decimal? GLeftread2, decimal? GLeftread3,
            decimal? RLeftread1, decimal? RLeftread2, decimal? RLeftread3,
            decimal? RightVa, decimal? RightBcva, decimal? RightIop,
            decimal? RightCycloread1, decimal? RightCycloread2, decimal? RightCycloread3,
            decimal? GRightread1, decimal? GRightread2, decimal? GRightread3,
            decimal? RRightread1, decimal? RRightread2, decimal? RRightread3,
            string RightLens, string RightCornea, string RightAdnexa,
            string RFundus, string RSquint, string RPostSegmentRemarks,
            string RPrp, string RIvi, string RCat, string RYag,

            string LFundus, string LSquint, string LPostSegmentRemarks,
            string LPrp, string LIvi, string LCat, string LYag,

            string decision,string anything)
        {
            if (id <= 0)
            {
                ModelState.AddModelError("", "Invalid examination ID");
                TempData["PatientName"] = TempData["PatientName"]?.ToString();
                TempData["PatientAge"] = TempData["PatientAge"]?.ToString();
                TempData["ExamId"] = id;
                return View("SecondAddPage", model);
            }

            var examination = await _context.Examinations.FindAsync(id);
            if (examination == null)
            {
                ModelState.AddModelError("", "Examination not found");
                TempData["PatientName"] = TempData["PatientName"]?.ToString();
                TempData["PatientAge"] = TempData["PatientAge"]?.ToString();
                TempData["ExamId"] = id;
                return View("SecondAddPage", model);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var leftEyeExam = new EyeExam
                {
                    ExamId = id,
                    EyeSide = "Left",
                    Va = LeftVa,
                    Bcva = LeftBcva,
                    Cycloread1 = LeftCycloread1,
                    Cycloread2 = LeftCycloread2,
                    Cycloread3 = LeftCycloread3,
                    Iop = LeftIop,
                    Lens = LeftLens,
                    Cornea = LeftCornea,
                    Adnexa = LeftAdnexa,
                    Fundus = LFundus,
                    Squint = LSquint,
                    Prp = LPrp,
                    Ivi = LIvi,
                    Cat = LCat,
                    Yag = LYag,
                    PostSegmentRemarks = LPostSegmentRemarks  ,
                    R1 = RLeftread1,
                    R2 = RLeftread2,
                    R3 = RLeftread3,
                    Gread1 = GLeftread1,
                    Gread2 = GLeftread2,
                    Gread3 = GLeftread3,
                };

                var rightEyeExam = new EyeExam
                {
                    ExamId = id,
                    EyeSide = "Right",
                    Va = RightVa,
                    Bcva = RightBcva,
                    Cycloread1 = RightCycloread1,
                    Cycloread2 = RightCycloread2,
                    Cycloread3 = RightCycloread3,
                    Iop = RightIop,
                    Lens = RightLens,
                    Cornea = RightCornea,
                    Adnexa = RightAdnexa,
                    Fundus = RFundus,
                    Squint = RSquint,
                    Prp = RPrp,
                    Ivi = RIvi,
                    Cat = RCat,
                    Yag = RYag,
                    PostSegmentRemarks = RPostSegmentRemarks,
                    R1 = RRightread1,
                    R2 = RRightread2,
                    R3 = RRightread3,
                    Gread1 = GRightread1,
                    Gread2 = GRightread2,
                    Gread3 = GRightread3,
                };
                if (anything == "mosalah")
                {
                    EyeExam left = await _context.EyeExams.FirstOrDefaultAsync(x => x.ExamId == id);
                    EyeExam Right = await _context.EyeExams.FirstOrDefaultAsync(x => x.ExamId == id && x.EyeExamId == left.EyeExamId + 1);
                    left.ExamId = id; Right.ExamId = id;
                    left.Va = LeftVa; Right.Va = RightVa;
                    left.Bcva = LeftBcva; Right.Bcva = RightBcva;
                    left.Cycloread1 = LeftCycloread1; Right.Cycloread1 = RightCycloread1;
                    left.Cycloread2 = LeftCycloread2; Right.Cycloread2 = RightCycloread2;
                    left.Cycloread3 = LeftCycloread3; Right.Cycloread3 = RightCycloread3;
                    left.Iop = LeftIop; Right.Iop = RightIop;
                    left.Lens = LeftLens; Right.Lens = RightLens;
                    left.Cornea = LeftCornea; Right.Cornea = RightCornea;
                    left.Adnexa = LeftAdnexa; Right.Adnexa = RightAdnexa;
                    left.Fundus = LFundus; Right.Fundus = RFundus;
                    left.Squint = LSquint; Right.Squint = RSquint;
                    left.Prp = LPrp; Right.Prp = RPrp;
                    left.Ivi = LIvi; Right.Ivi = RIvi;
                    left.Cat = LCat; Right.Cat = RCat;
                    left.Yag = LYag; Right.Yag = RYag;
                    left.PostSegmentRemarks = LPostSegmentRemarks; Right.PostSegmentRemarks = RPostSegmentRemarks;
                    left.R1 = RLeftread1; Right.R1 = RRightread1;
                    left.R2 = RLeftread2; Right.R2 = RRightread2;
                    left.R3 = RLeftread3; Right.R3 = RRightread3;
                    left.Gread1 = GLeftread1; Right.Gread1 = GRightread1;
                    left.Gread2 = GLeftread2; Right.Gread2 = GRightread2;
                    left.Gread3 = GLeftread3; Right.Gread3 = GRightread3;
                    _context.Update(left);
                    _context.Update(Right);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    _context.EyeExams.Add(leftEyeExam);
                    _context.EyeExams.Add(rightEyeExam);
                }

                examination.Decision =decision;
                _context.Examinations.Update(examination);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Eye examination data saved successfully for both eyes.";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", "Error saving eye examination data: " + ex.Message);
                return View("SecondAddPage", model);
            }
        }
    }
}