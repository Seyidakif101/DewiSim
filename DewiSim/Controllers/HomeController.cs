using DewiSim.Context;
using DewiSim.ViewModels.EmployeeViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DewiSim.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees.Select(x => new EmployeeGetVM()
            {
                Id = x.Id,
                Name = x.Name,
                Surname = x.Surname,
                ImagePath = x.ImagePath,
                PositionName = x.Position.Name,
                Fullname = x.Surname + "" + x.Name
            }).ToListAsync();
            return View(employees);
        }

    }
}
