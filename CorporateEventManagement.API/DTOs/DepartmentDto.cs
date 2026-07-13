namespace CorporateEventManagement.API.DTOs
{
    public class DepartmentDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        
        // Departmana ait kullanıcıların temel bilgileri
        public List<DepartmentUserDto> Users { get; set; } = new();
    }

    public class DepartmentUserDto
    {
        public int UserId { get; set; }
    }
}