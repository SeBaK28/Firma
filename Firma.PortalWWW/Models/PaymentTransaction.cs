using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Firma.PortalWWW.Models
{
public class PaymentTransaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Reservation")]
        public int ReservationId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Kwota płatności musi być większa niż 0.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Kwota Transakcji")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Data Transakcji")]
        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        [Display(Name = "Metoda Płatności")]
        public string PaymentMethod { get; set; } // np. "Karta Kredytowa", "BLIK", "Przelewy24"

        [Required]
        [Display(Name = "Status Płatności")]
        public bool IsSuccessful { get; set; }
    }
}