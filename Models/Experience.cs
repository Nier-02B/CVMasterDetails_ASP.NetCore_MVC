using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CVMasterDetails.Models
{
    public class Experience
    {
        public long Id { get; set; }
        public long UserId { get; set; }

        [Required]
        public string CompanyName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsCurrentJob { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public User? User { get; set; }

    }
}