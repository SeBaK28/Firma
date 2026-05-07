using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Firma.PortalWWW.Models
{
    public class ContactInquiry
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Imię i nazwisko nadawcy jest wymagane.")]
        [StringLength(100)]
        [Display(Name = "Nadawca")]
        public string SenderName { get; set; }

        [Required(ErrorMessage = "Adres e-mail jest wymagany, abyśmy mogli odpowiedzieć.")]
        [EmailAddress(ErrorMessage = "Niepoprawny format adresu e-mail.")]
        [Display(Name = "E-mail Nadawcy")]
        public string SenderEmail { get; set; }

        [Required(ErrorMessage = "Temat wiadomości jest wymagany.")]
        [StringLength(200)]
        [Display(Name = "Temat")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Treść wiadomości nie może być pusta.")]
        [StringLength(2000, ErrorMessage = "Wiadomość jest zbyt długa (max 2000 znaków).")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Treść Wiadomości")]
        public string Message { get; set; }

        [Display(Name = "Data Wysłania")]
        public DateTime SentAt { get; set; } = DateTime.Now;

        [Display(Name = "Czy rozwiązano?")]
        public bool IsResolved { get; set; } = false;
    }
}