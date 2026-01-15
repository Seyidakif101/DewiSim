using DewiSim.Context;
using DewiSim.Helper;
using DewiSim.Models;
using DewiSim.ViewModels.EmployeeViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DewiSim.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;

        public EmployeeController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderPath = Path.Combine(_environment.WebRootPath, "assets", "img");
        }
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees.Select(x => new EmployeeGetVM()
            {
                Id = x.Id,
                Name=x.Name,
                Surname=x.Surname,
                ImagePath=x.ImagePath,
                PositionName=x.Position.Name,
                Fullname=x.Surname+""+x.Name
            }).ToListAsync();
            return View(employees);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await _positionSendViewBag();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);
            if (!existPosition)
            {
                ModelState.AddModelError("PositionId", "Bele position yoxdur");
                return View(vm);
            }
            if (!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("Image", "Olcu 2 mb cox ola bilmez");
                return View(vm);
            }
            if (!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("Image", "image tipin olmaliidi");
                return View(vm);
            }
            string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);
            Employee employee = new()
            {
                Name=vm.Name,
                Surname=vm.Surname,
                PositionId=vm.PositionId,
                ImagePath=uniqueFileName,

            };
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            await _positionSendViewBag();
            var employee = await _context.Employees.FindAsync(id);
            if(employee is null)
            {
                return NotFound();
            }
            EmployeeUpdateVM vm = new(){
                Name = employee.Name,
                Surname = employee.Surname,
                PositionId = employee.PositionId
            };
            return View(vm);

        }
        [HttpPost]
        public async Task<IActionResult> Update(EmployeeUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);
            if (!existPosition)
            {
                ModelState.AddModelError("PositionId", "Bele position yoxdur");
                return View(vm);
            }
            if (!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("Image", "Olcu 2 mb cox ola bilmez");
                return View(vm);
            }
            if (!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("Image", "image tipin olmaliidi");
                return View(vm);
            }
            var existEmployee = await _context.Employees.FindAsync(vm.Id);
            existEmployee.Name = vm.Name;
            existEmployee.Surname = vm.Surname;
            existEmployee.PositionId = vm.PositionId;
            if(vm.Image is { })
            {
                string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);
                string olderFileName = Path.Combine(_folderPath, existEmployee.ImagePath);
                FileHelper.FileDelete(olderFileName);
                existEmployee.ImagePath = uniqueFileName;
            }
            _context.Employees.Update(existEmployee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if(employee is null)
            {
                return NotFound();
            }
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            string deleteFileName = Path.Combine(_folderPath, employee.ImagePath);
            FileHelper.FileDelete(deleteFileName);
            return RedirectToAction(nameof(Index));
        }
        private async Task _positionSendViewBag()
        {
            var positions =await _context.Positions.Select(p => new SelectListItem()
            {
                Value = p.Id.ToString(),
                Text = p.Name
            }).ToListAsync();
            ViewBag.Positions = positions;
        }
    }
}
