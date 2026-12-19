using CarSale.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CarSale.Controllers
{
    public class HomeController : Controller
    {
        public List<Owner>? Owners { get; set; }
        public List<Vehicle>? Vehicles { get; set; }
        public List<ServiceJob>? ServiceJobs { get; set; }
        public IActionResult Index()
        {
            GenerataData();
            var model = new IndexViewModel();
            model.Owners = Owners;
            model.Vehicles = Vehicles;
            model.ServiceJobs = ServiceJobs;
            var ServiceJob = new ServiceJob();
            ServiceJob.ServiceStatus = Status.NotStarted;
            return View(model);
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
        #region GenerateData
        private void GenerataData()
        {
           Owners = new List<Owner>
    {
        new Owner { Id = 1, Name = "Arshiya Khan",  Email = "arshiya@example.com", Dob = new DateTime(1920, 6, 2) },
        new Owner { Id = 2, Name = "Marco Rossi",   Email = "marco@example.com",   Dob = new DateTime(1991, 11, 15) },
        new Owner { Id = 3, Name = "Jenny Park",    Email = "jenny@example.com",   Dob = new DateTime(2001, 3, 28) },
        new Owner { Id = 4, Name = "David Alvarez", Email = "david@example.com" }
    };
            Vehicles = new List<Vehicle>
    {
        new Vehicle { Id = 1, OwnerId = 1, Make = "BMW",        Model = "M3",       Year = 2022, CreatedAt = DateTime.Now },
        new Vehicle { Id = 2, OwnerId = 1, Make = "Audi",       Model = "RS3",      Year = 2028, CreatedAt = DateTime.Now }, // future year                                                                                                                                        
        new Vehicle { Id = 3, OwnerId = 2, Make = "Volkswagen", Model = "Golf GTI", Year = 2019, CreatedAt = DateTime.Now },
        new Vehicle { Id = 4, OwnerId = 3, Make = "Subaru",     Model = "WRX STI",  Year = 2017, CreatedAt = DateTime.Now },
        new Vehicle { Id = 5, OwnerId = 3, Make = "Ford",       Model = "Mustang",  Year = 2024, CreatedAt = DateTime.Now, IsDeleted = true }
    };
            ServiceJobs = new List<ServiceJob>
    {
        new ServiceJob { Id = 1, VehicleId = 1, ServiceStatus = Status.Finished,   HourlyRate = 125.00m, CreatedAt = DateTime.Now.AddDays(-10) },
        new ServiceJob { Id = 2, VehicleId = 1, ServiceStatus = Status.Paid,       HourlyRate = 125.00m, CreatedAt = DateTime.Now.AddDays(-30) },
        new ServiceJob { Id = 3, VehicleId = 2, ServiceStatus = Status.NotStarted, HourlyRate = 150.00m, CreatedAt = DateTime.Now },
        new ServiceJob { Id = 4, VehicleId = 3, ServiceStatus = Status.InProgress, HourlyRate = 95.50m,  CreatedAt = DateTime.Now.AddDays(-2) },
        new ServiceJob { Id = 5, VehicleId = 3, ServiceStatus = Status.Blocked,    HourlyRate = 95.50m,  CreatedAt = DateTime.Now.AddDays(-1) },
        new ServiceJob { Id = 6, VehicleId = 4, ServiceStatus = Status.Ready,      HourlyRate = 110.00m, CreatedAt = DateTime.Now.AddDays(-5) },
        new ServiceJob { Id = 7, VehicleId = 4, ServiceStatus = Status.Started,    HourlyRate = 110.00m, CreatedAt = DateTime.Now }
    };
        }
        public void GenerateStupidDataOstadAsked()
        {
            
            var SelectedOwner = Owners.Where(a => a.Age > 18).Where(a => a.Vehicles.Count() > 0);
            var selectedVehicle = Vehicles.Where(v => v.Year > 2024).Where(v => v.ServiceJobs.Count()>0);
            var SelectedService = ServiceJobs.Where(a => a.ServiceStatus == Status.Finished);
            var SelectedServiceJobs = ServiceJobs.Select(x => new { x.Id, x.HourlyRate, x.ServiceStatus });
            var result = ServiceJobs.Skip(15).Take(25).ToList();
            
        }
        [HttpPost]
        public IActionResult Services(int SelectedVehicleId)
        {
            var model = new IndexViewModel();
            model.SelectedVehicle = SelectedVehicleId;
            GenerataData();
            model.ServiceJobs = ServiceJobs?.Where(x=>x.VehicleId == SelectedVehicleId).ToList();
            return View(model);
        }

    }
    #endregion
    
}
