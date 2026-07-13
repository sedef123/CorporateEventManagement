namespace CorporateEventManagement.API.DTOs
{
    public class TaskDto
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime Deadline { get; set; }
        public string TaskStatus { get; set; } = "To Do";
        public string Priority { get; set; } = "Medium";
        public int? EventId { get; set; }
        public string? EventName { get; set; }

        // Göreve atanan kullanıcıların sadece temel bilgileri (Döngüyü kırmak için)
        public List<AssignedUserDto> AssignedUsers { get; set; } = new();
    }

    public class AssignedUserDto
    {
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
    }
}