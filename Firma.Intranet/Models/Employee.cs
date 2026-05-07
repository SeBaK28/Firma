using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Firma.Intranet.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Numer PESEL jest wymagany.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "PESEL musi mieć dokładnie 11 cyfr.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "PESEL może składać się wyłącznie z cyfr.")]
        [Display(Name = "Numer PESEL")]
        public string PESEL { get; set; }

        [Required(ErrorMessage = "Imię pracownika jest wymagane.")]
        [StringLength(50)]
        [Display(Name = "Imię")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Nazwisko pracownika jest wymagane.")]
        [StringLength(100)]
        [Display(Name = "Nazwisko")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Stanowisko jest wymagane.")]
        [StringLength(50)]
        [Display(Name = "Stanowisko")]
        public string JobTitle { get; set; }

        [Required(ErrorMessage = "Data zatrudnienia jest wymagana.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data Zatrudnienia")]
        public DateTime HireDate { get; set; }

        [Range(20.00, 500.00, ErrorMessage = "Stawka godzinowa musi być w przedziale 20 - 500 PLN.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Stawka Godzinowa (PLN)")]
        public decimal HourlyRate { get; set; }
    }
}