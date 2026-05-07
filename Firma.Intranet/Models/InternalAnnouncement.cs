using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Firma.Intranet.Models
{
    public class InternalAnnouncement
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tytuł ogłoszenia jest wymagany.")]
        [StringLength(200, ErrorMessage = "Tytuł nie może przekroczyć 200 znaków.")]
        [Display(Name = "Tytuł Ogłoszenia")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Treść ogłoszenia jest wymagana.")]
        [DataType(DataType.Html)]
        [Display(Name = "Treść")]
        public string Content { get; set; }

        [Display(Name = "Data Publikacji")]
        public DateTime PublishedAt { get; set; } = DateTime.Now;

        [Required]
        [ForeignKey("Employee")]
        [Display(Name = "Autor")]
        public int AuthorEmployeeId { get; set; }

        [Display(Name = "Pilne (Wyróżnione)")]
        public bool IsUrgent { get; set; } = false;
    }
}