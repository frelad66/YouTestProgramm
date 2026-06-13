using System.ComponentModel.DataAnnotations;

namespace YouTestApp.Models
{
    public class ResultRule
    {
        public int Id { get; set; }

        [Required]
        public int TestId { get; set; } // К какому тесту относится
        public Test Test { get; set; }

        [Required]
        public int MinScore { get; set; } // Минимальная сумма баллов

        [Required]
        public int MaxScore { get; set; } // Максимальная сумма баллов

        [Required]
        public string Title { get; set; } // "Сангвиник", "Меланхолик"

        [Required]
        public string Description { get; set; } // Описание типа

        public string Recommendations { get; set; } // Рекомендации

        public string Icon { get; set; } // Иконка (🔥, 🌿, 🎭)
    }
}