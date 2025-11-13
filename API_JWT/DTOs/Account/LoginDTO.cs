using System.ComponentModel.DataAnnotations;

namespace API_JWT.DTOs.Account
{
    public class LoginDTO
    {
        private string _userName;
        [Required]
        public string UserName 
        { 
            get => _userName; 
            set => _userName = value.ToLower();
        
        }
        
        [Required]

        public string Password { get; set; }


    }
}
