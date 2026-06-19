using System.ComponentModel.DataAnnotations;

namespace PizzaShopApp.Models
{
    public class AdBlock
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Страница для размещения")]
        public string PageName { get; set; } = "Главная"; 

        [Required(ErrorMessage = "Укажите ссылку на изображение баннера")]
        [Display(Name = "URL Баннера")]
        public string ImageUrl { get; set; } = string.Empty;

        [Display(Name = "Ссылка при клике (необязательно)")]
        public string? TargetUrl { get; set; }
    }
}