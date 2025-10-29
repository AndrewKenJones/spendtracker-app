using System.ComponentModel.DataAnnotations;

namespace SpendTrack.Models
{
    public class Spending
    {
        public int Id { get; set; }
        public decimal Value { get; set; }
        
        [Required]
        public string? Description { get; set; }
    }
}
