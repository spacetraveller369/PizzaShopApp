using System.ComponentModel.DataAnnotations;

namespace PizzaShopApp.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required]
        public string UserEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Напишите текст отзыва")]
        [Display(Name = "Ваш отзыв")]
        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}