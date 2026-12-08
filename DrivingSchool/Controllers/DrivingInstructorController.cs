using Driving_School_Core.Interfaces;
using Driving_School_DB;
using Driving_School_DB.Entities;
using DrivingSchool.ViewModels.DrivingInstructor;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrivingSchool.Controllers
{
    public class DrivingInstructorController : Controller
    {
        private readonly IDrivingInstructorService _drivingInstructorService;
        public DrivingInstructorController(IDrivingInstructorService drivingInstructorService)
        {
            _drivingInstructorService = drivingInstructorService;
        }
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

        public IActionResult Create()
        {
            return View();
        }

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
<<<<<<< HEAD
                    Category = model.Category,
=======
                    Address = model.Address,
                    Category = (Driving_School_DB.Enums.Categories)model.Category,
>>>>>>> 0913d1eadbfc2abc1cbf24024c2809c973001b07
                    RegisteredOn = DateTime.Now,
                    IsGoneOff = false
                };

                await _drivingInstructorService.AddDrivingInstructorAsync(drivingInstructor);
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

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
<<<<<<< HEAD
=======
                Address = drivingInstructor.Address,
>>>>>>> 0913d1eadbfc2abc1cbf24024c2809c973001b07
                Category = drivingInstructor.Category
            };

            return View(model);
        }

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
<<<<<<< HEAD
                drivingInstructor.Category = model.Category;
                await context.SaveChangesAsync();
=======
                drivingInstructor.Address = model.Address;
                drivingInstructor.Category = (Driving_School_DB.Enums.Categories)model.Category;
                await _drivingInstructorService.UpdateDrivingInstructorAsync(drivingInstructor);
>>>>>>> 0913d1eadbfc2abc1cbf24024c2809c973001b07

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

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
