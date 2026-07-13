namespace CorporateEventManagement.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string? UserName { get; set; } // Nullable (Boş bırakılabilir)
        public string UserEmail { get; set; } = string.Empty; // Not Null
        public string UserStatus { get; set; } = "Active";

        // Foreign Key ID'leri (İlişkiler boş geçilebileceği için int? yaptık)
        public int? DepartmentId { get; set; }
        public int? RoleId { get; set; }

        // Navigation Properties (İlişkili tablolarla bağlantı kurmak için)
        public Department? Department { get; set; } // Nullable (Boş bırakılabilir) 
        public Role? Role { get; set; } // Nullable (Boş bırakılabilir)

        // Çoka Çok İlişki: Bir kullanıcı birden fazla göreve atanabilir
        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}