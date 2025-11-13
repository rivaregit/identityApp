using Microsoft.AspNetCore.Identity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace API_JWT.Models
{
    public class AppUser:IdentityUser<int>
    {
        [Required]
        public string Name { get; set; }

        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; } = true;

        //Nav
        public ICollection<AppUserRoleBridge> Roles { get; set; }
    }
}
