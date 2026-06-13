using System;

namespace YouTestApp.Models
{
    public class UserResult
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TestId { get; set; }
        public string ResultTitle { get; set; }
        public string Category { get; set; }
        public DateTime CompletedAt { get; set; }

        public User User { get; set; }
        public Test Test { get; set; }
        public string ResultDescription { get; set; }
        public string ResultRecommendations { get; set; }
    }
}