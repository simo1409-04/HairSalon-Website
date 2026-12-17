using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static HairSalon.Data.Common.ValidationConstants;

namespace HairSalon.Data.DTOs
{
    public class ProfileHairdresserDto
    {



        [Required(ErrorMessage = "Името е задължително")]
        [MaxLength(HairDresserConstants.NameMaxLength,
            ErrorMessage = "Името не трябва да надвишава {1} знака")]
        [RegularExpression(@"^[А-Яа-яЁёЪъЬьІіҺһ\s\-”„""']+$", ErrorMessage = "Името трябва да съдържа само букви на кирилица, интервали или тирета.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Имейл адресът е задължителен")]
        [EmailAddress(ErrorMessage = "Въведи валиден имейл адрес")]
        [RegularExpression(HairDresserConstants.EmailPattern, ErrorMessage = "Въведи валиден имейл адрес")]
        [MaxLength(HairDresserConstants.EmailMaxLength,
            ErrorMessage = "Имейл адресът не трябва да надвишава {1} знака")]
        public string Email { get; set; } = null!;


        [Required(ErrorMessage = "Въведете парола.")]
        [StringLength(100, ErrorMessage = "Паролата трябва да е между {2} и {1} знака.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Парола")]
        public string Password { get; set; } = default!;

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [DataType(DataType.Password)]
        [Display(Name = "Повтори паролата")]
        [Compare("Password", ErrorMessage = "Двете пароли не съвпадат.")]
        public string? ConfirmPassword { get; set; }



        [Required(ErrorMessage = "Снимката на сертификата е задължителна")]
        public IFormFile AcademicCertificate { get; set; } = null!;




        [Required(ErrorMessage = "Профилната снимка е задължителна")]
        public IFormFile ProfilePicture { get; set; } = null!;


        [MaxLength(HairDresserConstants.DetailsMaxLength)]
        public string? AdditionalInformation { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
    


    }
}
