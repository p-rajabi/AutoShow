using CarSale.Interfaces;
using System.Diagnostics.Eventing.Reader;

namespace CarSale
{
    public class DataTable: IDataTable
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
