using Microsoft.AspNetCore.Identity;
using System.Collections;
using System.Collections.Generic;

namespace API_JWT.Models
{
    public class AppRole:IdentityRole<int>
    {
        //Nav
            public ICollection<AppUserRoleBridge> Users { get; set; }
    }
}
