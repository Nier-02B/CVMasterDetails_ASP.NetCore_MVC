using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CVMasterDetails.Data;
using CVMasterDetails.Models;
using Microsoft.EntityFrameworkCore;

namespace CVMasterDetails.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DetailsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DetailsController(AppDbContext context) => _context = context;

        // Education: Add
        [Authorize]
        [HttpPost("education")]
        public async Task<IActionResult> AddEducation(EducationQualification dto)
        {
            _context.EducationQualifications.Add(dto);
            await _context.SaveChangesAsync();
            return Ok(dto);
        }

        // Education: Update
        [Authorize]
        [HttpPut("education/{id}")]
        public async Task<IActionResult> UpdateEducation(long id, EducationQualification updated)
        {
            var edu = await _context.EducationQualifications.FindAsync(id);
            if (edu == null) return NotFound();

            edu.DegreeName = updated.DegreeName;
            edu.Institute = updated.Institute;
            edu.PassingYear = updated.PassingYear;
            edu.Result = updated.Result;

            await _context.SaveChangesAsync();
            return Ok(edu);
        }

        // Education: Delete
        [Authorize]
        [HttpDelete("education/{id}")]
        public async Task<IActionResult> DeleteEducation(long id)
        {
            var edu = await _context.EducationQualifications.FindAsync(id);
            if (edu == null) return NotFound();
            _context.EducationQualifications.Remove(edu);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Experience: Add
        [Authorize]
        [HttpPost("experience")]
        public async Task<IActionResult> AddExperience(Experience dto)
        {
            _context.Experiences.Add(dto);
            await _context.SaveChangesAsync();
            return Ok(dto);
        }

        // Experience: Update
        [Authorize]
        [HttpPut("experience/{id}")]
        public async Task<IActionResult> UpdateExperience(long id, Experience updated)
        {
            var exp = await _context.Experiences.FindAsync(id);
            if (exp == null) return NotFound();

            exp.CompanyName = updated.CompanyName;
            exp.Position = updated.Position;
            exp.StartDate = updated.StartDate;
            exp.EndDate = updated.EndDate;
            exp.IsCurrentJob = updated.IsCurrentJob;

            await _context.SaveChangesAsync();
            return Ok(exp);
        }

        // Experience: Delete
        [Authorize]
        [HttpDelete("experience/{id}")]
        public async Task<IActionResult> DeleteExperience(long id)
        {
            var exp = await _context.Experiences.FindAsync(id);
            if (exp == null) return NotFound();
            _context.Experiences.Remove(exp);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
