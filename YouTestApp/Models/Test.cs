using System.ComponentModel.DataAnnotations;

namespace YouTestApp.Models
{
    public class Test
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
    }
}
