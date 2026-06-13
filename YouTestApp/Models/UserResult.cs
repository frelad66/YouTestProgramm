using System;

namespace YouTestApp.Models
{
    public class UserResult
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TestId { get; set; }
        public string ResultTitle { get; set; } // Например: "Сангвиник", "Лиса"
        public string Category { get; set; } // inner, style, people, hobby, totem, place
        public DateTime CompletedAt { get; set; } = DateTime.Now;

        // Навигационные свойства
        public User User { get; set; }
        public Test Test { get; set; }
    }
}