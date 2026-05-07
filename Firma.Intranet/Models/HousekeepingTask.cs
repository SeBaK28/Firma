using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Firma.Intranet.Models
{
    public class HousekeepingTask
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Numer pokoju jest wymagany.")]
        [StringLength(10)]
        [Display(Name = "Numer Pokoju")]
        public string RoomNumber { get; set; }

        [Required]
        [ForeignKey("Employee")]
        [Display(Name = "Przypisany Pracownik")]
        public int AssignedEmployeeId { get; set; }

        [Required]
        [Display(Name = "Rodzaj sprzątania")]
        public string TaskType { get; set; } // np. "Odświeżenie", "Sprzątanie po wyjeździe", "VIP"

        [Display(Name = "Status zadania")]
        public string Status { get; set; } = "Do zrobienia"; // Opcjonalnie można użyć Enum

        [DataType(DataType.Time)]
        [Display(Name = "Czas ukończenia")]
        public TimeSpan? CompletedAt { get; set; }
    }
}