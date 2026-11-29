namespace CarSale
{
    public class Vehicle: DataTable
    {
        public required string Make { get; set; }
        public required string Model { get; set; }
        public int Year { get; set; }
        public decimal Price { get; set; }
        public int OwnerId { get; set; }
        public Owner? Owner { get; set; }
        public List<ServiceJob>? ServiceJobs { get; set; }


    }
}
