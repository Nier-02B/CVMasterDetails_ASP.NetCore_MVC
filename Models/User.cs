using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CVMasterDetails.Models
{
    public class User
    {
        public long Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public bool IsActive { get; set; } = true;

        // Image path relative to wwwroot
        public string? ProfileImageUrl { get; set; }

        // For authentication (simple demonstration)
        [JsonIgnore]
        public string PasswordHash { get; set; } = string.Empty;

        public ICollection<EducationQualification> Educations { get; set; } = new List<EducationQualification>();
        public ICollection<Experience> Experiences { get; set; } = new List<Experience>();
    }
}
