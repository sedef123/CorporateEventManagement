using System;
using System.Collections.Generic;

namespace CorporateEventManagement.Entities
{
    public class Event
    {
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string EventStatus { get; set; } = "Planning";

        // İlişki: Bir etkinliğin birden fazla görevi (Task) olabilir
        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}