using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstateMonitoring.Server.Data;
using RealEstateMonitoring.Server.Models;
using System.ComponentModel.DataAnnotations;

namespace RealEstateMonitoring.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProjectsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/projects
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetProjects()
        {
            var projects = await _context.Projects
                .Include(p => p.Client)
                .ToListAsync();

            return Ok(projects.Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                StartDate = p.StartDate,
                Budget = p.Budget,
                Description = p.Description,
                ClientId = p.ClientId,
                ClientName = p.Client != null ? $"{p.Client.EmailAddress} - {p.Client.FirstName} {p.Client.LastName}" : null
            }).ToList());
        }

        // GET: api/projects/:id
        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectDetailDto>> GetProject(int id)
        {
            var project = await _context.Projects
                .Include(p => p.Client)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
            {
                return NotFound();
            }

            return Ok(new ProjectDetailDto
            {
                Id = project.Id,
                Name = project.Name,
                StartDate = project.StartDate,
                Budget = project.Budget,
                Description = project.Description,
                ClientId = project.ClientId,
                Client = project.Client != null ? new ClientSummaryDto
                {
                    Id = project.Client.Id,
                    FirstName = project.Client.FirstName,
                    MiddleName = project.Client.MiddleName,
                    LastName = project.Client.LastName,
                    Address = project.Client.Address,
                    PhoneNumber1 = project.Client.PhoneNumber1,
                    PhoneNumber2 = project.Client.PhoneNumber2,
                    EmailAddress = project.Client.EmailAddress
                } : null
            });
        }

        // POST: api/projects
        [HttpPost]
        public async Task<ActionResult<ProjectDto>> CreateProject(CreateProjectDto dto)
        {
            // Verify that no project with the same name already exists
            var projectExists = await _context.Projects.AnyAsync(p => p.Name == dto.Name);
            if (projectExists)
            {
                return BadRequest("A project with this name already exists. Please use a different name");
            }

            // Verify that the client exists
            var clientExists = await _context.Clients.AnyAsync(c => c.Id == dto.ClientId);
            if (!clientExists)
            {
                return BadRequest("Client does not exist");
            }

            // Ensure the date is UTC
            var startDate = dto.StartDate;
            if (startDate.Kind == DateTimeKind.Unspecified)
            {
                startDate = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
            }
            else if (startDate.Kind == DateTimeKind.Local)
            {
                startDate = startDate.ToUniversalTime();
            }

            var project = new Project
            {
                Name = dto.Name,
                StartDate = startDate == default ? DateTime.UtcNow : startDate,
                Budget = dto.Budget,
                Description = dto.Description,
                ClientId = dto.ClientId
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            var client = await _context.Clients.FindAsync(dto.ClientId);

            return CreatedAtAction(nameof(GetProject), new { id = project.Id }, new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                StartDate = project.StartDate,
                Budget = project.Budget,
                Description = project.Description,
                ClientId = project.ClientId,
                ClientName = client != null ? $"{client.EmailAddress} - {client.FirstName} {client.LastName}" : null
            });
        }

        // PUT: api/projects/:id
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProject(int id, UpdateProjectDto dto)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            // If changing the project name, verify the new name is unique
            if (project.Name != dto.Name)
            {
                var projectNameExists = await _context.Projects.AnyAsync(p => p.Name == dto.Name);
                if (projectNameExists)
                {
                    return BadRequest("This project name already exists, please try a different name");
                }
            }

            // If changing the client, verify the new client exists
            if (project.ClientId != dto.ClientId)
            {
                var clientExists = await _context.Clients.AnyAsync(c => c.Id == dto.ClientId);
                if (!clientExists)
                {
                    return BadRequest("Client does not exist");
                }
            }

            // Ensure the date is UTC
            var startDate = dto.StartDate;
            if (startDate.Kind == DateTimeKind.Unspecified)
            {
                startDate = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
            }
            else if (startDate.Kind == DateTimeKind.Local)
            {
                startDate = startDate.ToUniversalTime();
            }

            project.Name = dto.Name;
            project.StartDate = startDate;
            project.Budget = dto.Budget;
            project.Description = dto.Description;
            project.ClientId = dto.ClientId;

            _context.Projects.Update(project);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/projects/:id
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public decimal? Budget { get; set; }
        public string? Description { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
    }

    public class ProjectDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public decimal? Budget { get; set; }
        public string? Description { get; set; }
        public int ClientId { get; set; }
        public ClientSummaryDto Client { get; set; }
    }

    public class ClientSummaryDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber1 { get; set; }
        public string? PhoneNumber2 { get; set; }
        public string EmailAddress { get; set; }
    }

    public class CreateProjectDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        public decimal? Budget { get; set; }
        public string? Description { get; set; }
        [Required]
        public int ClientId { get; set; }
    }

    public class UpdateProjectDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        public decimal? Budget { get; set; }
        public string? Description { get; set; }
        [Required]
        public int ClientId { get; set; }
    }
}
