namespace CorporateEventManagement.API.DTOs
{
    public class AssignmentOverviewDto
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        
        // Bu göreve atanmış kişilerin listesi
        public List<AssignedUserDto> AssignedUsers { get; set; } = new();
    }
}