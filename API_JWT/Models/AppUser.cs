using Microsoft.AspNetCore.Identity;
using System;

namespace API_JWT.Models
{
    public class AppUser:IdentityUser<int>
    {
        public DateTime CreatedAt { get; set; }
        //public bool IsActive
    }
}
