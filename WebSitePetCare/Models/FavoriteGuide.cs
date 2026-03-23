namespace WebSitePetCare.Models
{
    public class FavoriteGuide
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int GuideId { get; set; }
        public PetCareGuide Guide { get; set; }
    }
}
