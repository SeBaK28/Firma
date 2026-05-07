using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Firma.Intranet.Models
{
    public class ShiftSchedule
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Employee")]
        [Display(Name = "Pracownik")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Data zmiany jest wymagana.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data Zmiany")]
        public DateTime ShiftDate { get; set; }

        [Required(ErrorMessage = "Godzina rozpoczęcia jest wymagana.")]
        [DataType(DataType.Time)]
        [Display(Name = "Godzina Rozpoczęcia")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "Godzina zakończenia jest wymagana.")]
        [DataType(DataType.Time)]
        [Display(Name = "Godzina Zakończenia")]
        public TimeSpan EndTime { get; set; }

        [StringLength(200, ErrorMessage = "Uwagi nie mogą przekraczać 200 znaków.")]
        [Display(Name = "Uwagi Menedżera")]
        public string Notes { get; set; }
    }
}