using Microsoft.AspNetCore.Mvc;
using Core.Models;
using System.Collections.Generic;

namespace WebApp.Controllers
{
    public class ClaimsController : Controller
    {
        // Mock data for prototype (non-functional)
        private List<Claim> GetMockClaims()
        {
            return new List<Claim>
            {
                new Claim
                {
                    ClaimId = 1,
                    ContractId = 1,
                    ClaimPeriodStart = DateTime.Now.AddMonths(-1),
                    ClaimPeriodEnd = DateTime.Now,
                    TotalAmount = 1200,
                    Description = "Monthly AI Lectures",
                    Status = "Pending",
                    Sessions = new List<LectureSession>
                    {
                        new LectureSession { SessionId = 1, Topic = "Intro to AI", DurationHours = 4, AttendeeCount = 20 }
                    }
                }
            };
        }

        public IActionResult Index()
        {
            var claims = GetMockClaims();
            return View(claims);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Claim());
        }

        [HttpPost]
        public IActionResult Create(Claim claim)
        {
            // Placeholder: Simulate submission
            TempData["Message"] = "Claim submitted successfully (simulation)";
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var claim = GetMockClaims().FirstOrDefault(c => c.ClaimId == id);
            if (claim == null) return NotFound();
            return View(claim);
        }
    }
}