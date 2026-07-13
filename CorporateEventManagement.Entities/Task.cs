using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CorporateEventManagement.Entities
{
    [Table("tasks")] // Fluent API ile de eşleştirme yapılabilir ama bu attribute ile de tabloyu eşleştirebiliriz   
    public class Task
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime Deadline { get; set; }
        public string TaskStatus { get; set; } = "To Do";
        public string Priority { get; set; } = "Medium";

        // Foreign Key: Her görev bir etkinliğe bağlı olmak zorunda
        [Column("event_id")] // PostgreSQL'deki gerçek kolon adı
        public int? EventId { get; set; }

        // EF Core'un Event tablosuna JOIN atabilmesi için gerekli navigasyon özelliği
        [ForeignKey("EventId")]  // C# tarafındaki hangi property ile bağlanacağını kesinleştiriyoruz
        public Event? Event { get; set; }

        // Çoka Çok İlişki: Bir göreve birden fazla kullanıcı atanabilir
        public ICollection<User> Users { get; set; } = new List<User>();

        // İlişki: Bir görevin birden fazla harcaması (Expense) olabilir
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}