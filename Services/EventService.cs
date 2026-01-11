using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private readonly List<Event> _events = GenerateEvents();

        private static List<Event> GenerateEvents()
        {
            var events = new List<Event>
            {
                new Event { Id = 1, Name = "Corporate Conference 2026", Date = new DateTime(2026, 2, 15), Location = "New York, NY", Description = "Annual corporate conference for networking and learning." },
                new Event { Id = 2, Name = "Summer Gala", Date = new DateTime(2026, 7, 20), Location = "Los Angeles, CA", Description = "Elegant summer gala with live music and dining." },
                new Event { Id = 3, Name = "Tech Workshop", Date = new DateTime(2026, 3, 10), Location = "San Francisco, CA", Description = "Hands-on workshop on emerging technologies." }
            };

            // Add more events for testing
            for (int i = 4; i <= 10; i++)
            {
                events.Add(new Event
                {
                    Id = i,
                    Name = $"Event {i}",
                    Date = new DateTime(2026, 1, 1).AddDays(i),
                    Location = $"Location {i}",
                    Description = $"Description for event {i}."
                });
            }

            return events;
        }

        public List<Event> GetEvents() => _events;

        public Event? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);
    }
}