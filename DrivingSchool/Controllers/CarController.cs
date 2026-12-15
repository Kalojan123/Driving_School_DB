using Driving_School_Core.Interfaces;
using Driving_School_DB.Entities;
using DrivingSchool.ViewModels.Car;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;

namespace DrivingSchool.Controllers
{
    [Authorize(Roles = "Admin,Driving instructor")]
    public class CarController : Controller
    {
        private readonly ICarService _carService;
        private readonly IDrivingInstructorService _drivingInstructorService;

        public CarController(ICarService carService, IDrivingInstructorService drivingInstructorService)
        {
            _carService = carService;
            _drivingInstructorService = drivingInstructorService;
        }
        private async Task LoadDrivingInstructors(List<int> selectedDrivingInstructors = null)
        {
            var drivingInstructorsList = await _drivingInstructorService.GetAllDrivingInstructorsAsync();
            var drivingInstructors = drivingInstructorsList.Select(x => new
            {
                x.Id,
                FullName = x.Name
            });
            ViewBag.DrivingInstructors = new MultiSelectList(drivingInstructors, "Id", "FullName", selectedDrivingInstructors);
        }
        public async Task<IActionResult> Index(string? brand = null, string? model = null, int? minYear = null, string? sortOrder = null)
        {
            var cars = await _carService.GetAllCarsAsync(brand, model, minYear, sortOrder);
            var _model = new List<IndexVM>();
            foreach (var car in cars)
            {
                _model.Add(new IndexVM
                {
                    Id = car.Id,
                    Brand = car.Brand,
                    Model = car.Model,
                    LicensePlate = car.LicensePlate,
                    DrivingInstructorName = string.Join(", ", car.DrivingInstructorsCars.Select(dc => dc.DrivingInstructor.Name))
                });
            }
            ViewBag.Brand = brand;
            ViewBag.Model = model;
            ViewBag.MinYear = minYear;
            ViewBag.SortOrder = sortOrder;
            return View(_model);
        }
        public async Task<IActionResult> Details(int id)
        {
            var car = await _carService.GetCarWithDrivingInstructorsAsync(id);
            if (car == null)
            {
                return NotFound();
            }
            var model = new DetailsVM
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model,
                Color = car.Color,
                Year = car.Year,
                LicensePlate = car.LicensePlate,
                Mileage = car.Mileage,
                DrivingInstructorName = string.Join(", ", car.DrivingInstructorsCars.Select(dc => dc.DrivingInstructor.Name))
            };
            return View(model);
        }
        public async Task<IActionResult> Create()
        {
            await LoadDrivingInstructors();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateVM carVM)
        {
            if (ModelState.IsValid)
            {
                var car = new Car
                {
                    Brand = carVM.Brand,
                    Model = carVM.Model,
                    Color = carVM.Color,
                    Year = carVM.Year,
                    LicensePlate = carVM.LicensePlate,
                    Mileage = carVM.Mileage
                };

                foreach (var drivingInstructorId in carVM.DrivingInstructorIds)
                {
                    car.DrivingInstructorsCars.Add(new DrivingInstructorsCars
                    {
                        DrivingInstructorId = drivingInstructorId
                    });
                }
                await _carService.AddCarAsync(car);
                return RedirectToAction(nameof(Index));
            }
            await LoadDrivingInstructors(carVM.DrivingInstructorIds);
            return View(carVM);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var car = await _carService.GetCarWithDrivingInstructorsAsync(id);
            if (car == null)
            {
                return NotFound();
            }
            var model = new EditVM
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model,
                Color = car.Color,
                Year = car.Year,
                LicensePlate = car.LicensePlate,
                Mileage = car.Mileage,
                DrivingInstructorIds = car.DrivingInstructorsCars.Select(dc => dc.DrivingInstructorId).ToList()
            };
            await LoadDrivingInstructors(model.DrivingInstructorIds);
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditVM carVM)
        {
            if (id != carVM.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var car = await _carService.GetCarWithDrivingInstructorsAsync(id);

                if (car == null)
                {
                    return NotFound();
                }

                car.Brand = carVM.Brand;
                car.Model = carVM.Model;
                car.Color = carVM.Color;
                car.Year = carVM.Year;
                car.LicensePlate = carVM.LicensePlate;
                car.Mileage = carVM.Mileage;

                car.DrivingInstructorsCars.Clear();

                foreach (var drivingInstructorId in carVM.DrivingInstructorIds)
                {
                    car.DrivingInstructorsCars.Add(new DrivingInstructorsCars
                    {
                        DrivingInstructorId = drivingInstructorId,
                        CarId = car.Id
                    });
                }

                await _carService.UpdateCarAsync(car, carVM.DrivingInstructorIds);
                return RedirectToAction(nameof(Index));
            }

            await LoadDrivingInstructors(carVM.DrivingInstructorIds);
            return View(carVM);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var car = await _carService.GetCarByIdAsync(id);

            if (car == null)
            {
                return NotFound();
            }

            var model = new DeleteVM
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model,
                LicensePlate = car.LicensePlate
            };

            return View(model);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _carService.GetCarByIdAsync(id);

            await _carService.DeleteCarAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}
