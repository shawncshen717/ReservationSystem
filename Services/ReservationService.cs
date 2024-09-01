using System;
using System.Collections.Generic;

namespace ReservationSystem.Services
{
    public interface IReservationRepository
    {
        int Add(Reservation reservation);
        List<Reservation> GetAll();
        bool Remove(int id);
    }

    public class InMemoryReservationRepository : IReservationRepository
    {
        private readonly List<Reservation> _reservations = new();
        private int _nextId = 1;

        public int Add(Reservation reservation)
        {
            reservation.Id = _nextId++;
            _reservations.Add(reservation);
            return reservation.Id;
        }

        public List<Reservation> GetAll()
        {
            return new List<Reservation>(_reservations);
        }

        public bool Remove(int id)
        {
            var res = _reservations.Find(r => r.Id == id);
            if (res == null) return false;
            _reservations.Remove(res);
            return true;
        }
    }

    public class Reservation
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime When { get; set; }
        public int PartySize { get; set; }
        public override string ToString()
        {
            return $"#{Id}: {Name} ({Email}), {When:G}, party of {PartySize}";
        }
    }

    public class ReservationService
    {
        private readonly IReservationRepository _repo;
        public ReservationService(IReservationRepository repo)
        {
            _repo = repo;
        }

        public (bool Success, string Value, string Error) CreateReservation(string name, string email, DateTime when, int party)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
                return (false, null, "Name and email required.");
            var reservation = new Reservation
            {
                Name = name,
                Email = email,
                When = when,
                PartySize = party
            };
            var id = _repo.Add(reservation);
            return (true, reservation.ToString(), null);
        }

        public List<string> ListReservations()
        {
            var all = _repo.GetAll();
            var result = new List<string>();
            foreach (var r in all)
                result.Add(r.ToString());
            return result;
        }

        public (bool Success, string Error) CancelReservation(int id)
        {
            var ok = _repo.Remove(id);
            return ok ? (true, null) : (false, "Reservation not found.");
        }
    }
}
