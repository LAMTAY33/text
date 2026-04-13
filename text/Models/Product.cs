using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace text.Models
{
    [Table("car")]
    public class Product
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("NameCar")]
        public string Name { get; set; } = string.Empty;

        [Column("DescriptionCar")]
        public string Description { get; set; } = string.Empty;

        [Column("Price")]
        public decimal Price { get; set; }

        [Column("ImgUrl")]
        public string ImageUrl { get; set; } = string.Empty;

        [Column("Category")]
        public string Category { get; set; } = string.Empty;

        [Column("stock")]
        public int Stock { get; set; }
    }
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string LongDescription { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Duration { get; set; } = string.Empty;
        public List<string> Features { get; set; } = new List<string>();
    }
}

