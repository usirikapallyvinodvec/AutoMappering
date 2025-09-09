using System.ComponentModel.DataAnnotations;

namespace AutoMappering.Models
{
    public class EmpDTO
    {
        [Key]

        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? EmailId { get; set; }
        public string? Gender { get; set; }

       int Age { get; set; }
    }
}
