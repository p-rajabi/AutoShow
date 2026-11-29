namespace CarSale
{
    public class ServiceJob
    {
        public int Id { get; set; }
        public DateTime Created { get; set; }
        public int VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; }
        public Status JobStatus { get; set; }
    }
}
