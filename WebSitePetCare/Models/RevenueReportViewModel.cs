using Microsoft.AspNetCore.Mvc;

namespace WebSitePetCare.Models
{
    public class RevenueReportViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Order> Orders { get; set; } = new();
        public List<int> AvailableYears { get; set; } = new();
    }

}

