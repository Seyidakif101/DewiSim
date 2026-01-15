using System.ComponentModel.DataAnnotations;

namespace DewiSim.ViewModels.EmployeeViewModels
{
    public class EmployeeGetVM
    {
        public int Id { get; set; }
        [Required, MaxLength(256), MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(256), MinLength(3)]
        public string Surname { get; set; } = string.Empty;
        [Required, MaxLength(256), MinLength(3)]
        public string PositionName { get; set; } = string.Empty;
        [Required, MaxLength(256), MinLength(3)]
        public string Fullname { get; set; } = string.Empty;
        [Required, MaxLength(1000), MinLength(3)]
        public string ImagePath { get; set; } = string.Empty;

    }
}
