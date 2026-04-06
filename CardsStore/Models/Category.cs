using System.ComponentModel.DataAnnotations;

namespace CardsStore.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string Description { get; set; } 

        public string IconPath { get; set; } 

        public string GradientClass { get; set; } 

        public int CardCount { get; set; }

        public virtual ICollection<Card> Cards { get; set; }
    }
}
