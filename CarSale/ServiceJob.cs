namespace CarSale
{
    public class ServiceJob
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal HourlyRate { get; set; }
        public int VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; }
        public Status ServiceStatus { get; set; }
    }
}
