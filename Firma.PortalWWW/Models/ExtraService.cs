using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Firma.PortalWWW.Models
{
    public class ExtraService
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa usługi jest wymagana.")]
        [StringLength(100, ErrorMessage = "Nazwa usługi nie może być dłuższa niż 100 znaków.")]
        [Display(Name = "Nazwa Usługi (np. Masaż, Transfer)")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Opis nie może przekroczyć 500 znaków.")]
        [Display(Name = "Opis usługi")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Cena usługi jest wymagana.")]
        [Range(0.00, 5000.00, ErrorMessage = "Cena musi wynosić od 0 do 5000 zł.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Cena (PLN)")]
        public decimal Price { get; set; }

        [Display(Name = "Dostępna do rezerwacji online?")]
        public bool IsAvailableOnline { get; set; } = true;
    }
}