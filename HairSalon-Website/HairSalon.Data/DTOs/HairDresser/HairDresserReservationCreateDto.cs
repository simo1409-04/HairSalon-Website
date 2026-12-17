namespace HairSalon.Data.DTOs.HairDresser
{
    public class HairDresserReservationCreateDto
    {
        public string Name { get; set; } = null!;

        public string ProfilePictureUrl { get; set; }
        public Guid Value { get; set; }
    }
}
