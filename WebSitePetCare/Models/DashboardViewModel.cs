namespace WebSitePetCare.Models
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalGuides { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }
        public int TotalOrderedProducts { get; set; }
        public decimal TotalRevenue { get; set; } // Thêm cột doanh thu
    }



}
