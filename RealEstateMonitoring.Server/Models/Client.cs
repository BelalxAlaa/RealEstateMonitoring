using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateMonitoring.Server.Models
{
    [Table("clients")]
    public class Client
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("first_name")]
        [Required]
        public string FirstName { get; set; }

        [Column("middle_name")]
        [Required]
        public string MiddleName { get; set; }

        [Column("last_name")]
        [Required]
        public string LastName { get; set; }

        [Column("address")]
        [Required]
        public string Address { get; set; }

        [Column("phone_number_1")]
        [Required]
        public string PhoneNumber1 { get; set; }

        [Column("phone_number_2")]
        public string? PhoneNumber2 { get; set; }

        [Column("email_address")]
        [Required]
        public string EmailAddress { get; set; }

        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
