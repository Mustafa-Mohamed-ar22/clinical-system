using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ophthalmology_Clinical_system_01.ContextFolder;
using ophthalmology_Clinical_system_01.Models;
using ophthalmology_Clinical_system_01.Models.ViewModels;
using System.Diagnostics;
namespace ophthalmology_Clinical_system_01.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            var dashboard = new DashboardViewModel
            {
                TotalPatients = await _context.Patients.CountAsync(),
                TotalDoctors = await _context.Doctors.CountAsync(),
                TodayExaminations = await _context.Examinations
                    .CountAsync(e => e.ExamDate == today),
                TodayRevenue = await _context.AssistantSalaries
                    .Where(a => _context.Examinations
                        .Any(e => e.ExamId == a.ExamId && e.ExamDate == today))
                    .SumAsync(a => a.TotalFee),
                RecentPatients = await _context.Patients
                    .OrderByDescending(p => p.PatientId)
                    .Take(5)
                    .Select(p => new RecentPatient
                    {
                        PatientId = p.PatientId,
                        Name = p.Name,
                        Age = p.Age,
                        LastVisit = _context.Examinations
                            .Where(e => e.PatientId == p.PatientId)
                            .OrderByDescending(e => e.ExamDate)
                            .Select(e => e.ExamDate)
                            .FirstOrDefault()
                    })
                    .ToListAsync(),
                TodayExaminationsList = await _context.Examinations
                    .Where(e => e.ExamDate == today)
                    .OrderBy(e => e.ExamDate)
                    .Select(e => new TodayExamination
                    {
                        ExamId = e.ExamId,
                        PatientName = e.Patient.Name,
                        DoctorName = e.Doctor.Name,
                        ExamTime = e.ExamDate
                    })
                    .ToListAsync()
            };

            return View(dashboard);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
