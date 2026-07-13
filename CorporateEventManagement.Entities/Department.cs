namespace CorporateEventManagement.Entities
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty; // Departman adı boş olamaz

        // İlişki: Bir departmanda birden fazla kullanıcı olabilir
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}