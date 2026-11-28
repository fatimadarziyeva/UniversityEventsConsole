using System;
using System.Collections.Generic;
using System.Linq;

namespace UniversityEventsConsole
{
    public class EventManager
    {
        private readonly List<Event> _events = new List<Event>();
        private int _nextId = 1;

        public void AddEvent(string name, DateTime eventDate, int maxParticipants)
        {
            ValidateEvent(name, eventDate, maxParticipants);

            var newEvent = new Event
            {
                Id = _nextId++,
                Name = name.Trim(),
                EventDate = eventDate,
                MaxParticipants = maxParticipants
            };

            _events.Add(newEvent);
            FileLogger.Log("Add Event", "Success");
        }

        public List<Event> GetAllEvents()
        {
            FileLogger.Log("List Events", $"Success ({_events.Count} items)");
            return _events;
        }

        public Event GetEventById(int id)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);
            if (ev == null)
            {
                throw new KeyNotFoundException($"ID-si {id} olan tədbir tapılmadı.");
            }

            FileLogger.Log("Find Event", $"Success (ID: {id})");
            return ev;
        }

        private void ValidateEvent(string name, DateTime eventDate, int maxParticipants)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidEventException("Tədbirin adı boş ola bilməz.");
            }

            if (maxParticipants <= 0)
            {
                throw new InvalidEventException("Maksimum iştirakçı sayı 0-dan böyük olmalıdır.");
            }

            if (eventDate < DateTime.Now)
            {
                throw new InvalidEventException("Tədbirin tarixi keçmiş tarix ola bilməz.");
            }
        }
    }
}