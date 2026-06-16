using System.ComponentModel.DataAnnotations;

namespace YouTestApp.Models
{
    public class ResultRule
    {
        public int Id { get; set; }

        [Required]
        public int TestId { get; set; }
        public Test Test { get; set; }

        [Required]
        public int MinScore { get; set; }

        [Required]
        public int MaxScore { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        public string Recommendations { get; set; } 

        public string Icon { get; set; } 
    }
}