using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels.Plans
{
    public class PlanViewModel
    {
        public int ID { get; set; }

        [StringLength(50, ErrorMessage = "Name can't be longer than 50 characters.")]
        public string Name { get; set; } = null!;

        [Range(typeof(decimal), "0.1", "10000", ErrorMessage = "Price must be between 0.1 and 10000.")]
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;

        [Range(1, 365, ErrorMessage = "DurationInDays must be between 1 and 365.")]
        [Display(Name = "Duration (Days)")]
        public int DurationInDays { get; set; }

        [StringLength(500, ErrorMessage = "Description can't be longer than 500 characters.")]
        public string Description { get; set; } = null!;
    }
}
