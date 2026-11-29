using System.Diagnostics.Eventing.Reader;

namespace CarSale.Interfaces
{
    public interface IDataTable
    {
        int Id { get; set; }
        DateTime CreatedAt { get; set; }
        bool IsDeleted { get; set; }

    }
}
