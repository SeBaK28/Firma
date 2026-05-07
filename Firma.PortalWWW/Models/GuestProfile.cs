using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Firma.PortalWWW.Models
{
    public class GuestProfile
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Imię jest wymagane.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Imię musi mieć od 2 do 50 znaków.")]
        [RegularExpression(@"^[a-zA-ZąćęłńóśźżĄĆĘŁŃÓŚŹŻ\s]+$", ErrorMessage = "Imię może zawierać tylko litery.")]
        [Display(Name = "Imię")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Nazwisko jest wymagane.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Nazwisko musi mieć od 2 do 100 znaków.")]
        [Display(Name = "Nazwisko")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Adres e-mail jest wymagany.")]
        [EmailAddress(ErrorMessage = "Podano niepoprawny format adresu e-mail.")]
        [Display(Name = "Adres E-mail")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Numer telefonu jest wymagany.")]
        [Phone(ErrorMessage = "Podano niepoprawny format numeru telefonu.")]
        [RegularExpression(@"^\+?[0-9\s\-]{9,15}$", ErrorMessage = "Numer telefonu zawiera niedozwolone znaki.")]
        [Display(Name = "Numer Telefonu")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Zgoda na Newsletter")]
        public bool AcceptsMarketing { get; set; } = false;
    }
}