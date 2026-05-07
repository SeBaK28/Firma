using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Firma.Intranet.Models
{
    public class DailyFinancialReport
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Data raportu jest wymagana.")]
        [DataType(DataType.Date)]
        [Display(Name = "Dzień Raportowy")]
        public DateTime ReportDate { get; set; }

        [Required]
        [Range(0, 1000000, ErrorMessage = "Przychód musi być wartością dodatnią.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Całkowity Przychód (PLN)")]
        public decimal TotalRevenue { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Stan kasy nie może być ujemny.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Stan Gotówki w Kasie (PLN)")]
        public decimal CashInRegister { get; set; }

        [Required]
        [ForeignKey("Employee")]
        [Display(Name = "Zatwierdzone przez")]
        public int GeneratedByEmployeeId { get; set; }

        [Display(Name = "Zweryfikowano przez Księgowość")]
        public bool IsVerified { get; set; } = false;
    }
}