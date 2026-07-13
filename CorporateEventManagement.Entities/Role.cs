namespace CorporateEventManagement.Entities
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty; // Rol adı boş olamaz

        // İlişki: Bir rolde birden fazla kullanıcı olabilir
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}