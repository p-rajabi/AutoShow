namespace CarSale
{
    public class Owner
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public DateTime? Dob { get; set; }
        public List<Vehicle>? Vehicles { get; set; }
        public int Age {
            get
            {
                if(Dob.HasValue)
                {
                    return DateTime.Now.Year - Dob.Value.Year;
                }
                else
                {
                    return 0;
                }


            }
        }
           

    }
}
