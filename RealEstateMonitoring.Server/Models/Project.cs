using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateMonitoring.Server.Models
{
    [Table("projects")]
    public class Project
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        [Required]
        public string Name { get; set; }

        [Column("start_date")]
        [Required]
        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        [Column("budget")]
        public decimal? Budget { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("client_id")]
        [Required]
        public int ClientId { get; set; }

        public Client Client { get; set; }
    }
}
