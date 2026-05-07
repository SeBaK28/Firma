using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Firma.PortalWWW.Models
{
public class GuestReview
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Reservation")]
        [Display(Name = "Rezerwacja")]
        public int ReservationId { get; set; }

        [Required(ErrorMessage = "Ocena jest wymagana.")]
        [Range(1, 5, ErrorMessage = "Ocena musi być w skali od 1 do 5 gwiazdek.")]
        [Display(Name = "Ocena (1-5)")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Treść opinii jest wymagana.")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Opinia musi zawierać od 10 do 1000 znaków.")]
        [Display(Name = "Treść Opinii")]
        public string Comment { get; set; }

        [Display(Name = "Data Wystawienia")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Zatwierdzona do publikacji")]
        public bool IsApproved { get; set; } = false;
    }
}