using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CVMasterDetails.Models
{
    public class EducationQualification
    {
        public long Id { get; set; }
        public long UserId { get; set; }

        [Required]
        public string DegreeName { get; set; } = string.Empty;
        public string Institute { get; set; } = string.Empty;
        public int PassingYear { get; set; }
        public string Result { get; set; } = string.Empty;

        [JsonIgnore]
        [ValidateNever]
        public User? User { get; set; }

    }
}