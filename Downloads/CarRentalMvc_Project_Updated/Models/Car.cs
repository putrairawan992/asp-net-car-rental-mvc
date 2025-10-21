using System.ComponentModel.DataAnnotations;

namespace CarRentalMvc.Models
{
    public enum CarStatus { Available = 0, Rented = 1 }

    public class Car
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string MakeModel { get; set; }

        [Required]
        public decimal PricePerDay { get; set; }

        [Required, StringLength(50)]
        public string LicensePlate { get; set; }

        public CarStatus Status { get; set; }
    }
}
