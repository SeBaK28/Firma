using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Firma.PortalWWW.Models
{
    public class RoomCategory
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Nazwa kategorii jest wymagana.")]
        [StringLength(100, ErrorMessage = "Nazwa nie może przekroczyć 100 znaków.")]
        [Display(Name = "Nazwa Kategorii")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Opis pokoju jest wymagany.")]
        [MinLength(50, ErrorMessage = "Opis musi zawierać minimum 50 znaków, aby był wartościowy dla klienta.")]
        [Display(Name = "Opis Pokoju")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Cena bazowa jest wymagana.")]
        [Range(100.00, 10000.00, ErrorMessage = "Cena musi mieścić się w przedziale od 100 zł do 10 000 zł.")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Cena za noc (PLN)")]
        public decimal BasePricePerNight { get; set; }

        [Range(1, 6, ErrorMessage = "Pojemność pokoju musi wynosić od 1 do 6 osób.")]
        [Display(Name = "Maksymalna liczba gości")]
        public int MaxGuests { get; set; }
    }
}