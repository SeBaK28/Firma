using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Firma.Intranet.Models
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa firmy dostawcy jest wymagana.")]
        [StringLength(150)]
        [Display(Name = "Nazwa Firmy")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Numer NIP jest wymagany.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Numer NIP musi składać się dokładnie z 10 cyfr bez myślników.")]
        [Display(Name = "NIP")]
        public string NIP { get; set; }

        [Required(ErrorMessage = "E-mail kontaktowy jest wymagany.")]
        [EmailAddress(ErrorMessage = "Nieprawidłowy format e-mail.")]
        [Display(Name = "E-mail Kontaktowy")]
        public string ContactEmail { get; set; }

        [Phone(ErrorMessage = "Nieprawidłowy format telefonu.")]
        [Display(Name = "Telefon Kontaktowy")]
        public string ContactPhone { get; set; }

        [Display(Name = "Aktywny Dostawca")]
        public bool IsActive { get; set; } = true;
    }
}