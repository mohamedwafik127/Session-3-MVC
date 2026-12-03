using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels.Plans
{
    public class UpdatePlanViewModel
    {
        public int ID { get; set; }

        [StringLength(50, ErrorMessage = "Name can't be longer than 50 characters.")]
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = null!;

        [Range(typeof(decimal), "0.1", "10000", ErrorMessage = "Price must be between 0.1 and 10000.")]
        public decimal Price { get; set; }

        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        [Display(Name = "Duration (Days)")]
        public int DurationInDays { get; set; }

        [StringLength(500, ErrorMessage = "Description can't be longer than 500 characters.")]
        public string Description { get; set; } = null!;
    }
}