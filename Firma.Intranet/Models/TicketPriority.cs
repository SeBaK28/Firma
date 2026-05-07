using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Firma.Intranet.Models
{
        public enum TicketPriority
    {
        [Display(Name = "Niski")] Low = 1,
        [Display(Name = "Średni")] Medium = 2,
        [Display(Name = "Wysoki")] High = 3,
        [Display(Name = "Krytyczny")] Critical = 4
    }
}