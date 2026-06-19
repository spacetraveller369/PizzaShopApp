using System.ComponentModel.DataAnnotations;

namespace PizzaShopApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название продукта")]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите цену")]
        [Display(Name = "Цена")]
        public decimal Price { get; set; }

        [Display(Name = "Изображение (URL)")]
        public string ImageUrl { get; set; } = "/images/default-pizza.png";

        [Required]
        [Display(Name = "Категория")]
        public string Category { get; set; } = "Пицца"; 

        
        public List<Review> Reviews { get; set; } = new();
    }
}