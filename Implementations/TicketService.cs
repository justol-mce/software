using System;
using System.Threading.Tasks;
using BusTicketing.DTOs;
using BusTicketing.Models;
using BusTicketing.Repositories.Interfaces;
using BusTicketing.Services.Interfaces;

namespace BusTicketing.Services.Implementations
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly IBarangayRepository _barangayRepository;

        private const decimal BaseFare = 12m;
        private const double BaseDistance = 5.0;
        private const decimal PerKm = 2.20m;

        public TicketService(ITicketRepository ticketRepository, IBarangayRepository barangayRepository)
        {
            _ticketRepository = ticketRepository;
            _barangayRepository = barangayRepository;
        }

        public decimal ComputeFare(double distance)
        {
            if (distance <= BaseDistance) return BaseFare;
            var extra = Math.Max(0.0, distance - BaseDistance);
            var fare = BaseFare + (decimal)extra * PerKm;
            return Math.Round(fare, 2);
        }

        public async Task<int> CreateTicketAsync(CreateTicketInputDto dto)
        {
            // Basic validation at service layer (repositories confirm existence)
            var from = await _barangayRepository.GetByIdAsync(dto.FromBarangayId);
            var to = await _barangayRepository.GetByIdAsync(dto.ToBarangayId);
            if (from == null || to == null) throw new ArgumentException("Invalid barangay selection.");

            var ticket = new Ticket
            {
                FromBarangayId = dto.FromBarangayId,
                ToBarangayId = dto.ToBarangayId,
                Distance = dto.Distance,
                Fare = dto.Fare,
                DateCreated = DateTime.Now
            };

            var created = await _ticketRepository.AddAsync(ticket);
            return created.Id;
        }

        public async Task<TicketOutputDto> GetTicketAsync(int id)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id);
            if (ticket == null) return null;

            return new TicketOutputDto
            {
                Id = ticket.Id,
                FromBarangay = ticket.FromBarangay?.Name,
                FromMunicipality = ticket.FromBarangay?.Municipality?.Name,
                ToBarangay = ticket.ToBarangay?.Name,
                ToMunicipality = ticket.ToBarangay?.Municipality?.Name,
                Distance = ticket.Distance,
                Fare = ticket.Fare,
                DateCreated = ticket.DateCreated
            };
        }
    }
}