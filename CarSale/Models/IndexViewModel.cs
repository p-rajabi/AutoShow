
namespace CarSale.Models
{
    public class IndexViewModel
    {
        public List<Owner>? Owners { get; set; }
        public List<Vehicle>? Vehicles { get; set; }
        public IEnumerable<ServiceJob>? ServiceJobs { get; set; } 
        public int SelectedVehicle { get; set; }
    }
}
