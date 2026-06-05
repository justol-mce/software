using System.ComponentModel.DataAnnotations;

namespace BusTicketing.DTOs
{
    public class CreateTicketInputDto
    {
        [Required]
        public int FromMunicipalityId { get; set; }

        [Required]
        public int FromBarangayId { get; set; }

        [Required]
        public int ToMunicipalityId { get; set; }

        [Required]
        public int ToBarangayId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Distance must be greater than 0")]
        public double Distance { get; set; }

        [Required]
        [Range(0.0, double.MaxValue, ErrorMessage = "Fare must not be negative")]
        public decimal Fare { get; set; }
    }
}