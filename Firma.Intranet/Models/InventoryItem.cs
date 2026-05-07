using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Firma.Intranet.Models
{
    public class InventoryItem
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa przedmiotu / towaru jest wymagana.")]
        [StringLength(200)]
        [Display(Name = "Nazwa Towaru")]
        public string ItemName { get; set; }

        [Required(ErrorMessage = "Kategoria magazynowa jest wymagana.")]
        [StringLength(50)]
        [Display(Name = "Kategoria")]
        public string Category { get; set; } // np. "Kosmetyki", "Pościel", "Minibar"

        [Required]
        [Range(0, 10000, ErrorMessage = "Ilość na stanie nie może być ujemna.")]
        [Display(Name = "Ilość na stanie")]
        public int QuantityInStock { get; set; }

        [Required]
        [Range(1, 500, ErrorMessage = "Próg alarmowy musi być większy niż 0.")]
        [Display(Name = "Próg alarmowy (Minimalna ilość)")]
        public int AlertThreshold { get; set; }

        [StringLength(50)]
        [Display(Name = "Jednostka miary")]
        public string UnitOfMeasure { get; set; } // np. "szt.", "litry", "kg"
    }
}