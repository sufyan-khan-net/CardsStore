using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CardsStore.Models
{
    public class Card
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } 

        public string ShortDescription { get; set; } 

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } 

        public string ImageUrl { get; set; }
        
        public string RarityBadge { get; set; } 
        public bool IsHot { get; set; } 

        public bool IsFavorite { get; set; } 

        
        [Required]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }
    }

}
