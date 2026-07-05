using System.Collections.Generic;

namespace AbbyVorsterCustomerTracker.Models
{
    public class CustomerListViewModel
    {
        public IList<Customer> Customers { get; set; } = new List<Customer>();
        public string? NameFilter { get; set; }
        public string? VatNumberFilter { get; set; }
        public int PageIndex { get; set; }
        public int TotalPages { get; set; }
        public string SortField { get; set; } = "Name";
        public bool SortDescending { get; set; }
    }
}
