using System.ComponentModel.DataAnnotations;

namespace DewiSim.ViewModels.EmployeeViewModels
{
    public class EmployeeCreateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(256), MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(256), MinLength(3)]
        public string Surname { get; set; } = string.Empty;
        [Required]
        public int PositionId { get; set; }
        [Required]
        public IFormFile Image { get; set; } = null!;

    }
}
