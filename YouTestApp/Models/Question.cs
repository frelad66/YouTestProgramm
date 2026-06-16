using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace YouTestApp.Models
{
    public class Question
    {
        public int Id { get; set; }
        [Required]
        public string Text { get; set; }
        public int TestId { get; set; }

        [JsonIgnore]
        public Test Test { get; set; }

        public ICollection<Answer> Answers { get; set; } = new List<Answer>();

        [NotMapped]
        public string DisplayText => $"{Test?.Name} - {Text}";
    }
}
