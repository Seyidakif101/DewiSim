using Microsoft.AspNetCore.Identity;

namespace DewiSim.Models
{
    public class AppUser:IdentityUser
    {
        public string Fulname { get; set; } = string.Empty;
    }
}
