using DewiSim.Models.Common;

namespace DewiSim.Models
{
    public class Employee:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public int PositionId { get; set; }
        public Position Position { get; set; } = null!;


    }
}
