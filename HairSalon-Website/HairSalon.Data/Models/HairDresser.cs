using HairSalon.Data.Models.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static HairSalon.Data.Common.ValidationConstants;

namespace HairSalon.Data.Models
{

    [Index(nameof(UserId), IsUnique = true)]
    public class HairDresser
    {

        [Key]
        public Guid Id { get; set; }


      


        [Required]
        [MaxLength(HairDresserConstants.NameMaxLength, ErrorMessage = "Името не трябва да надвишава {1} знака")]

        public string Name { get; set; } = null!;



        [Required]
        [MaxLength(HairDresserConstants.AcademicCertificateUrlMaxLength)]

        public string AcademicCertificateUrl { get; set; } = null!;

        [Required]
        [MaxLength(HairDresserConstants.ProfilePictureUrlMaxLength)]

        public string ProfilePictureUrl { get; set; } = null!;

        [MaxLength(HairDresserConstants.DetailsMaxLength)]
        [Required]

        public string AdditionalInformation { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; } 


        public virtual ApplicationUser User { get; set; } = null!;



        public virtual ICollection<Reservation> Reservations { get; set; } = new HashSet<Reservation>();

    }
}
