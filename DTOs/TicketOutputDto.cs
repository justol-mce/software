using System;

namespace BusTicketing.DTOs
{
    public class TicketOutputDto
    {
        public int Id { get; set; }
        public string FromMunicipality { get; set; }
        public string FromBarangay { get; set; }
        public string ToMunicipality { get; set; }
        public string ToBarangay { get; set; }
        public double Distance { get; set; }
        public decimal Fare { get; set; }
        public DateTime DateCreated { get; set; }
    }
}