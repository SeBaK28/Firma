using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Firma.PortalWWW.Models
{
    public class PromotionPackage
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tytuł promocji jest wymagany.")]
        [StringLength(150)]
        [Display(Name = "Tytuł Pakietu")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Procent zniżki jest wymagany.")]
        [Range(1, 99, ErrorMessage = "Zniżka musi wynosić od 1% do 99%.")]
        [Display(Name = "Wartość Zniżki (%)")]
        public int DiscountPercentage { get; set; }

        [Required(ErrorMessage = "Data rozpoczęcia promocji jest wymagana.")]
        [DataType(DataType.Date)]
        [Display(Name = "Ważne Od")]
        public DateTime ValidFrom { get; set; }

        [Required(ErrorMessage = "Data zakończenia promocji jest wymagana.")]
        [DataType(DataType.Date)]
        [Display(Name = "Ważne Do")]
        public DateTime ValidTo { get; set; }

        [Display(Name = "Promocja Aktywna")]
        public bool IsActive { get; set; } = true;
    }
}