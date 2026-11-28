using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Plan
    {
        public int ID { get; set; }

        [StringLength(50, ErrorMessage = "Name can't be longer than 50 characters.")]
        public string Name { get; set; } = null!;

        [Range(0.1, 99999999.99, ErrorMessage = "Price must be between 0 and 9999999999.99.")]
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;

        [Range(1, 365, ErrorMessage = "DurationInDays must be between 1 and 365.")]
        public int DurationInDays { get; set; }

        [StringLength(500, ErrorMessage = "Description can't be longer than 500 characters.")]
        public string Description { get; set; } = null!;
        public ICollection<MemberShip> MemberShips { get; set; } = new HashSet<MemberShip>();
    }
}
