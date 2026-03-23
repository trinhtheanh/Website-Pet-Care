namespace WebSitePetCare.Models
{
    public class PetImage
    {
        public int Id { get; set; }

        public string Url { get; set; } = string.Empty; // Đường dẫn ảnh

        public int PetCareGuideId { get; set; } // FK đến PetCareGuide

        public PetCareGuide? PetCareGuide { get; set; } // Navigation Property
    }
}
