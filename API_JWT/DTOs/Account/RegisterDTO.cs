using APIUtitlity;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace API_JWT.DTOs.Account
{
    public class RegisterDTO
    {
        private string _name;

        [Required]
        [StringLength (15, MinimumLength=3, ErrorMessage ="Name (username) must be at least {2}, and maximum {1} characters")]
        [RegularExpression(SD.UserNameRegex,ErrorMessage ="Name must start with a letter and contain only letters (a-z, A-Z) and numbers ( 0-9)")]
        //public string Name 
        //{ get=>_name;
        //  set=>_name=value.ToLower();
        //}
        public string Name { get; set; }

        private string _email;

        [Required]
        [StringLength(40, MinimumLength = 3, ErrorMessage = "Name must be at least {2}, and maximum {1} characters")]
        [RegularExpression(SD.EmailRegex, ErrorMessage = "Invalid email address")]
        public string Email
        {
            get => _email;
            set => _email = value.ToLower();
        }


        [Required]
        [StringLength(15, MinimumLength = 6, ErrorMessage = "UserName must be at least (2), and maximum (1) characters")]
        public string Password
        {
            get;set;
        }


    }
}
