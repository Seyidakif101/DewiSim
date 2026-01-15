using DewiSim.Context;
using DewiSim.Helper;
using DewiSim.Models;
using DewiSim.ViewModels.PositionViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DewiSim.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PositionController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var positions = await _context.Positions.Select(x => new PositionGetVM()
            {
                Id = x.Id,
                Name = x.Name
            }).ToListAsync();
            return View(positions);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(PositionCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            
            Position position = new()
            {
                Name = vm.Name

            };
            await _context.Positions.AddAsync(position);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var position = await _context.Positions.FindAsync(id);
            if (position is null)
            {
                return NotFound();
            }
            PositionUpdateVM vm = new()
            {
                Name = position.Name
            };
            return View(vm);

        }
        [HttpPost]
        public async Task<IActionResult> Update(PositionUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existPosition = await _context.Positions.FindAsync(vm.Id);
            existPosition.Name = vm.Name;
            
            _context.Positions.Update(existPosition);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var position = await _context.Positions.FindAsync(id);
            if (position is null)
            {
                return NotFound();
            }
            _context.Positions.Remove(position);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
