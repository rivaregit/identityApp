using Microsoft.AspNetCore.Identity;

namespace API_JWT.Models
{
    public class AppUserRoleBridge:IdentityUserRole<int>
    {
        //Nav
        public AppUser User { get; set; }
        public AppRole Role { get; set; }
    }
}
