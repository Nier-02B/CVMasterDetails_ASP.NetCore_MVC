using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CVMasterDetails.Data;
using CVMasterDetails.DTOs;
using CVMasterDetails.Models;
using Microsoft.EntityFrameworkCore;

namespace CVMasterDetails.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public UsersController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ================================
        // GET ALL USERS
        // ================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .Include(u => u.Educations)
                .Include(u => u.Experiences)
                .ToListAsync();

            return Ok(users);
        }

        // ================================
        // GET SINGLE USER
        // ================================
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var user = await _context.Users
                .Include(u => u.Educations)
                .Include(u => u.Experiences)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return NotFound();
            return Ok(user);
        }

        // ================================
        // CREATE USER + DETAILS
        // ================================
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(UserCreateDto dto)
        {
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                BirthDate = dto.BirthDate,
                IsActive = dto.IsActive,
                ProfileImageUrl = dto.ProfileImageUrl
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            if (dto.Educations != null)
            {
                foreach (var e in dto.Educations)
                {
                    e.UserId = user.Id;
                    _context.EducationQualifications.Add(e);
                }
            }

            if (dto.Experiences != null)
            {
                foreach (var ex in dto.Experiences)
                {
                    ex.UserId = user.Id;
                    _context.Experiences.Add(ex);
                }
            }

            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
        }

        // ================================
        // BASIC UPDATE (MASTER ONLY)
        // ================================
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, FullUpdateDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            if (!string.IsNullOrEmpty(dto.FullName)) user.FullName = dto.FullName;
            if (!string.IsNullOrEmpty(dto.Phone)) user.Phone = dto.Phone;
            if (dto.BirthDate.HasValue) user.BirthDate = dto.BirthDate.Value;
            if (dto.IsActive.HasValue) user.IsActive = dto.IsActive.Value;

            await _context.SaveChangesAsync();
            return Ok("Updated successfully");
        }

        // ================================
        // DELETE USER + all details
        // ================================
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok("User and all details deleted successfully");

        }

        // ================================
        // UPLOAD IMAGE
        // ================================
        [Authorize]
        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is empty");

            var uploads = Path.Combine(_env.WebRootPath ?? "wwwroot", "images");
            if (!Directory.Exists(uploads))
                Directory.CreateDirectory(uploads);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploads, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            // Return only the path
            return Ok(new { imagePath = $"images/{fileName}" });
        }


        // ================================
        // FULL UPDATE (MASTER + DETAILS)
        // ================================
        [Authorize]
        [HttpPut("update-full/{id}")]
        public async Task<IActionResult> UpdateFull(long id, FullUpdateDto dto)
        {
            var user = await _context.Users
                .Include(u => u.Educations)
                .Include(u => u.Experiences)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return NotFound();

            // Update Master
            if (!string.IsNullOrEmpty(dto.FullName)) user.FullName = dto.FullName;
            if (!string.IsNullOrEmpty(dto.Phone)) user.Phone = dto.Phone;
            if (dto.BirthDate.HasValue) user.BirthDate = dto.BirthDate.Value;
            if (dto.IsActive.HasValue) user.IsActive = dto.IsActive.Value;

            /* ==========================
               EDUCATION DELETE
            ========================== */
            if (dto.DeletedEducationIds != null)
            {
                var delEdu = user.Educations
                    .Where(e => dto.DeletedEducationIds.Contains(e.Id))
                    .ToList();

                _context.EducationQualifications.RemoveRange(delEdu);
            }

            /* ==========================
               EDUCATION ADD/UPDATE
            ========================== */
            if (dto.Educations != null)
            {
                foreach (var eduDto in dto.Educations)
                {
                    if (eduDto.Id == 0) // NEW
                    {
                        var newEdu = new EducationQualification
                        {
                            UserId = id,
                            DegreeName = eduDto.DegreeName,
                            Institute = eduDto.Institute,
                            PassingYear = eduDto.PassingYear,
                            Result = eduDto.Result
                        };
                        _context.EducationQualifications.Add(newEdu);
                    }
                    else // UPDATE
                    {
                        var oldEdu = user.Educations.FirstOrDefault(x => x.Id == eduDto.Id);
                        if (oldEdu != null)
                        {
                            oldEdu.DegreeName = eduDto.DegreeName;
                            oldEdu.Institute = eduDto.Institute;
                            oldEdu.PassingYear = eduDto.PassingYear;
                            oldEdu.Result = eduDto.Result;
                        }
                    }
                }
            }

            /* ==========================
               EXPERIENCE DELETE
            ========================== */
            if (dto.DeletedExperienceIds != null)
            {
                var delExp = user.Experiences
                    .Where(e => dto.DeletedExperienceIds.Contains(e.Id))
                    .ToList();

                _context.Experiences.RemoveRange(delExp);
            }

            /* ==========================
               EXPERIENCE ADD/UPDATE
            ========================== */
            if (dto.Experiences != null)
            {
                foreach (var expDto in dto.Experiences)
                {
                    if (expDto.Id == 0) // NEW
                    {
                        var newExp = new Experience
                        {
                            UserId = id,
                            CompanyName = expDto.CompanyName,
                            Position = expDto.Position,
                            StartDate = expDto.StartDate,
                            EndDate = expDto.EndDate,
                            IsCurrentJob = expDto.IsCurrentJob
                        };
                        _context.Experiences.Add(newExp);
                    }
                    else // UPDATE
                    {
                        var oldExp = user.Experiences.FirstOrDefault(x => x.Id == expDto.Id);
                        if (oldExp != null)
                        {
                            oldExp.CompanyName = expDto.CompanyName;
                            oldExp.Position = expDto.Position;
                            oldExp.StartDate = expDto.StartDate;
                            oldExp.EndDate = expDto.EndDate;
                            oldExp.IsCurrentJob = expDto.IsCurrentJob;
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();
            return Ok("CV fully updated successfully");
        }
    }
}
