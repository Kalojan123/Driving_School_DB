using Driving_School_Core.Interfaces;
using Driving_School_DB;
using Driving_School_DB.Entities;
using DrivingSchool.ViewModels.DrivingInstructor;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Driving_School_DB.Enums;

namespace DrivingSchool.Controllers
{
    [Authorize]
    public class DrivingInstructorController : Controller
    {
        private readonly IDrivingInstructorService _drivingInstructorService;
        public DrivingInstructorController(IDrivingInstructorService drivingInstructorService)
        {
            _drivingInstructorService = drivingInstructorService;
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var drivingInstructors = await _drivingInstructorService.GetAllDrivingInstructorsAsync();

            var model = new List<IndexVM>();

            foreach (var drivingInstructor in drivingInstructors)
            {
                model.Add(new IndexVM
                {
                    Id = drivingInstructor.Id,
                    Name = drivingInstructor.Name,
                    Email = drivingInstructor.Email,
                    PhoneNumber = drivingInstructor.PhoneNumber,
                    Category = drivingInstructor.Category
                });
            }
            return View(model);
        }
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var drivingInstructor = await _drivingInstructorService.GetDrivingInstructorByIdAsync(id);

            if (drivingInstructor == null)
            {
                return NotFound();
            }

            var model = new DetailsVM
            {
                Id = drivingInstructor.Id,
                Name = drivingInstructor.Name,                
                Email = drivingInstructor.Email,
                PhoneNumber = drivingInstructor.PhoneNumber,
                Category = drivingInstructor.Category,
                RegisteredOn = drivingInstructor.RegisteredOn,
                ClientsNames = string.Join(", ",drivingInstructor.Clients.Select(c => c.FirstName + " " + c.LastName))
            };

            return View(model);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateVM model)
        {
            if (ModelState.IsValid)
            {
                var drivingInstructor = new DrivingInstructor
                {
                    Name = model.Name,                    
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    Category = (Categories)model.Category,
                    RegisteredOn = DateTime.Now,
                    IsGoneOff = false,
                    IsAccepted = true
                };

                await _drivingInstructorService.AddDrivingInstructorAsync(drivingInstructor);
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var drivingInstructor = await _drivingInstructorService.GetDrivingInstructorByIdAsync(id);
            if (drivingInstructor == null)
            {
                return NotFound();
            }
            var model = new EditVM
            {
                Id = drivingInstructor.Id,
                Name = drivingInstructor.Name,                
                Email = drivingInstructor.Email,
                PhoneNumber = drivingInstructor.PhoneNumber,
                Category = drivingInstructor.Category
            };

            return View(model);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var drivingInstructor = await _drivingInstructorService.GetDrivingInstructorByIdAsync(id);

                if (drivingInstructor == null)
                {
                    return NotFound();
                }

                drivingInstructor.Name = model.Name;
                drivingInstructor.Email = model.Email;
                drivingInstructor.PhoneNumber = model.PhoneNumber;
                drivingInstructor.Category = model.Category;
                drivingInstructor.Category = (Driving_School_DB.Enums.Categories)model.Category;
                await _drivingInstructorService.UpdateDrivingInstructorAsync(drivingInstructor);
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var drivingInstructor = await _drivingInstructorService.GetDrivingInstructorByIdAsync(id);

            if (drivingInstructor == null)
            {
                return NotFound();
            }

            var model = new DeleteVM
            {
                Id = drivingInstructor.Id,
                Name = drivingInstructor.Name
            };

            return View(model);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _drivingInstructorService.DeleteDrivingInstructorAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
