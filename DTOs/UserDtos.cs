using CVMasterDetails.Models;

namespace CVMasterDetails.DTOs
{
    public class UserCreateDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public bool IsActive { get; set; } = true;
        public string? ProfileImageUrl { get; set; }

        public List<EducationQualification>? Educations { get; set; }
        public List<Experience>? Experiences { get; set; }
    }


    public class EducationDto
    {
        public long Id { get; set; }    // 0 = new item
        public string DegreeName { get; set; } = string.Empty;
        public string Institute { get; set; } = string.Empty;
        public int PassingYear { get; set; }
        public string Result { get; set; } = string.Empty;
    }

    public class ExperienceDto
    {
        public long Id { get; set; }    // 0 = new item
        public string CompanyName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsCurrentJob { get; set; }
    }


    public class FullUpdateDto
    {
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public DateTime? BirthDate { get; set; }
        public bool? IsActive { get; set; }

        // DETAILS
        public List<EducationDto>? Educations { get; set; }
        public List<long>? DeletedEducationIds { get; set; }

        public List<ExperienceDto>? Experiences { get; set; }
        public List<long>? DeletedExperienceIds { get; set; }
    }

}
