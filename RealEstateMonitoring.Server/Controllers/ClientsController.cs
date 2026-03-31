using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstateMonitoring.Server.Data;
using RealEstateMonitoring.Server.Models;

namespace RealEstateMonitoring.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/clients
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients()
        {
            var clients = await _context.Clients
                .Include(c => c.Projects)
                .ToListAsync();

            return Ok(clients.Select(c => new ClientDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                MiddleName = c.MiddleName,
                LastName = c.LastName,
                Address = c.Address,
                PhoneNumber1 = c.PhoneNumber1,
                PhoneNumber2 = c.PhoneNumber2,
                EmailAddress = c.EmailAddress,
                DisplayName = $"{c.EmailAddress} - {c.FirstName} {c.LastName}",
                Projects = c.Projects.Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    StartDate = p.StartDate,
                    Budget = p.Budget,
                    Description = p.Description,
                    ClientId = p.ClientId
                }).ToList()
            }).ToList());
        }

        // GET: api/clients/:id
        [HttpGet("{id}")]
        public async Task<ActionResult<ClientDto>> GetClient(int id)
        {
            var client = await _context.Clients
                .Include(c => c.Projects)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
            {
                return NotFound();
            }

            return Ok(new ClientDto
            {
                Id = client.Id,
                FirstName = client.FirstName,
                MiddleName = client.MiddleName,
                LastName = client.LastName,
                Address = client.Address,
                PhoneNumber1 = client.PhoneNumber1,
                PhoneNumber2 = client.PhoneNumber2,
                EmailAddress = client.EmailAddress,
                DisplayName = $"{client.EmailAddress} - {client.FirstName} {client.LastName}",
                Projects = client.Projects.Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    StartDate = p.StartDate,
                    Budget = p.Budget,
                    Description = p.Description,
                    ClientId = p.ClientId
                }).ToList()
            });
        }

        // POST: api/clients
        [HttpPost]
        public async Task<ActionResult<ClientDto>> CreateClient(CreateClientDto dto)
        {
            // Validate email format (must end with @gmail.com)
            if (!dto.EmailAddress.EndsWith("@gmail.com"))
            {
                return BadRequest("Please enter a proper email address ending with @gmail.com");
            }

            // Verify that no client with the same email already exists
            var emailExists = await _context.Clients.AnyAsync(c => c.EmailAddress == dto.EmailAddress);
            if (emailExists)
            {
                return BadRequest("This user already exists, please try a different email address");
            }

            // Validate phone number format
            if (!IsValidEgyptianPhoneNumber(dto.PhoneNumber1))
            {
                return BadRequest("Phone Number 1 must be exactly 11 digits starting with 0 (e.g., 01001234567) or start with +20 (e.g., +201001234567)");
            }

            // Validate optional phone number if provided
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber2) && !IsValidEgyptianPhoneNumber(dto.PhoneNumber2))
            {
                return BadRequest("Phone Number 2 must be exactly 11 digits starting with 0 (e.g., 01001234567) or start with +20 (e.g., +201001234567)");
            }

            var client = new Client
            {
                FirstName = dto.FirstName,
                MiddleName = dto.MiddleName,
                LastName = dto.LastName,
                Address = dto.Address,
                PhoneNumber1 = dto.PhoneNumber1,
                PhoneNumber2 = dto.PhoneNumber2,
                EmailAddress = dto.EmailAddress
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetClient), new { id = client.Id }, new ClientDto
            {
                Id = client.Id,
                FirstName = client.FirstName,
                MiddleName = client.MiddleName,
                LastName = client.LastName,
                Address = client.Address,
                PhoneNumber1 = client.PhoneNumber1,
                PhoneNumber2 = client.PhoneNumber2,
                EmailAddress = client.EmailAddress,
                DisplayName = $"{client.EmailAddress} - {client.FirstName} {client.LastName}",
                Projects = new List<ProjectDto>()
            });
        }

        // PUT: api/clients/:id
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClient(int id, UpdateClientDto dto)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
            {
                return NotFound();
            }

            // Validate email format (must end with @gmail.com)
            if (!dto.EmailAddress.EndsWith("@gmail.com"))
            {
                return BadRequest("Please enter a proper email address ending with @gmail.com");
            }

            // If changing the email, verify no other client has the same email
            if (client.EmailAddress != dto.EmailAddress)
            {
                var emailExists = await _context.Clients.AnyAsync(c => c.EmailAddress == dto.EmailAddress);
                if (emailExists)
                {
                    return BadRequest("This user already exists, please try a different email address");
                }
            }

            // Validate phone number format
            if (!IsValidEgyptianPhoneNumber(dto.PhoneNumber1))
            {
                return BadRequest("Phone Number 1 must be exactly 11 digits starting with 0 (e.g., 01001234567) or start with +20 (e.g., +201001234567)");
            }

            // Validate optional phone number if provided
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber2) && !IsValidEgyptianPhoneNumber(dto.PhoneNumber2))
            {
                return BadRequest("Phone Number 2 must be exactly 11 digits starting with 0 (e.g., 01001234567) or start with +20 (e.g., +201001234567)");
            }

            client.FirstName = dto.FirstName;
            client.MiddleName = dto.MiddleName;
            client.LastName = dto.LastName;
            client.Address = dto.Address;
            client.PhoneNumber1 = dto.PhoneNumber1;
            client.PhoneNumber2 = dto.PhoneNumber2;
            client.EmailAddress = dto.EmailAddress;

            _context.Clients.Update(client);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Helper method to validate Egyptian phone numbers
        private bool IsValidEgyptianPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            // Remove spaces
            phoneNumber = phoneNumber.Replace(" ", "");

            // Format 1: 0XXXXXXXXXXX (11 digits starting with 0)
            if (phoneNumber.StartsWith("0") && phoneNumber.Length == 11 && phoneNumber.All(char.IsDigit))
                return true;

            // Format 2: +20XXXXXXXXXX (country code +20 followed by 10 digits)
            if (phoneNumber.StartsWith("+20") && phoneNumber.Length == 13)
            {
                var digits = phoneNumber.Substring(3);
                return digits.All(char.IsDigit);
            }

            return false;
        }

        // DELETE: api/clients/:id
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
            {
                return NotFound();
            }

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class ClientDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber1 { get; set; }
        public string PhoneNumber2 { get; set; }
        public string EmailAddress { get; set; }
        public string DisplayName { get; set; }
        public List<ProjectDto> Projects { get; set; }
    }

    public class CreateClientDto
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber1 { get; set; }
        public string PhoneNumber2 { get; set; }
        /// <summary>
        /// Email address must end with @gmail.com
        /// </summary>
        public string EmailAddress { get; set; }
    }

    public class UpdateClientDto
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber1 { get; set; }
        public string PhoneNumber2 { get; set; }
        /// <summary>
        /// Email address must end with @gmail.com
        /// </summary>
        public string EmailAddress { get; set; }
    }
}
