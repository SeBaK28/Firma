using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Firma.PortalWWW.Models
{
    public class Reservation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("GuestProfile")]
        [Display(Name = "Gość")]
        public int GuestProfileId { get; set; }

        [Required]
        [ForeignKey("RoomCategory")]
        [Display(Name = "Kategoria Pokoju")]
        public int RoomCategoryId { get; set; }

        [Required(ErrorMessage = "Data zameldowania jest wymagana.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data Zameldowania (Check-In)")]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Data wymeldowania jest wymagana.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data Wymeldowania (Check-Out)")]
        public DateTime CheckOutDate { get; set; }

        [Required(ErrorMessage = "Liczba dorosłych jest wymagana.")]
        [Range(1, 10, ErrorMessage = "Rezerwacja musi obejmować od 1 do 10 osób dorosłych.")]
        [Display(Name = "Liczba dorosłych")]
        public int NumberOfAdults { get; set; }

        [StringLength(500, ErrorMessage = "Życzenia specjalne nie mogą przekroczyć 500 znaków.")]
        [Display(Name = "Życzenia specjalne")]
        public string SpecialRequests { get; set; }
    }
}