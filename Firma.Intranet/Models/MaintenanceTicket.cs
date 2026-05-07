using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Firma.Intranet.Models;

namespace Firma.Intranet.Models
{
    public class MaintenanceTicket
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Lokalizacja (np. numer pokoju) jest wymagana.")]
        [StringLength(50)]
        [Display(Name = "Lokalizacja / Nr Pokoju")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Opis usterki jest wymagany.")]
        [MinLength(10, ErrorMessage = "Opis usterki jest zbyt krótki. Podaj więcej szczegółów.")]
        [MaxLength(1000, ErrorMessage = "Opis usterki nie może przekroczyć 1000 znaków.")]
        [Display(Name = "Opis Usterki")]
        public string IssueDescription { get; set; }

        [Required]
        [Display(Name = "Priorytet")]
        public TicketPriority Priority { get; set; } // Oczekuje Enum: Low, Medium, High, Critical

        [Display(Name = "Data Zgłoszenia")]
        public DateTime ReportedAt { get; set; } = DateTime.Now;

        [Display(Name = "Czy rozwiązano?")]
        public bool IsResolved { get; set; } = false;

        [Display(Name = "Uwagi technika")]
        [StringLength(500)]
        public string ResolutionNotes { get; set; }
    }
}