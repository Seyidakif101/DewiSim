using DewiSim.Models.Common;

namespace DewiSim.Models
{
    public class Position:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Employee> Employees { get; set; } = [];
    }
}
