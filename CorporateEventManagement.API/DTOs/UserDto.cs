/*DTO, yani açılımıyla Data Transfer Object (Veri Transfer Nesnesi), 
katmanlı yazılım mimarilerinde veriyi bir noktadan başka bir noktaya 
taşırken sadece ihtiyaç duyulan kısımlarını paketlemek için kullanılan 
bir tasarım desenidir (Design Pattern).

DTO kullanarak: Veritabanı modelimizi dış dünyadan saklarız, araya bir duvar 
öreriz ve sadece frontend'in görmesine izin verdiğimiz güvenli bir kopya sunarız.

DTO kullanarak: İç içe geçmiş devasa nesne ağaçları oluşturmak yerine, ilişkili 
tablodaki veriyi (DepartmentName gibi) düz bir metin (string) haline getirip döngüyü tamamen kırarız.

DTO kullanarak: JSON paketinin boyutunu dramatik ölçüde küçültürüz. Frontend sadece ihtiyacı 
olan departmentName değerini alır, geriye kalan binlerce satırlık gereksiz veri transfer edilmez.

DTO kullanarak: Veriyi frontend ekibinin ekranda doğrudan basabileceği en ideal, 
en "düz" (flat) ve temiz formata getirmiş oluruz.

*/

namespace CorporateEventManagement.API.DTOs
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string UserStatus { get; set; } = "Active";
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; } // İç içe büyük nesne yerine direkt düz metin
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }       // Direkt düz metin
    }
}