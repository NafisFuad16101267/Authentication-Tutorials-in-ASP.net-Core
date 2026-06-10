using System.ComponentModel.DataAnnotations;

namespace FirstCoreMVCWebApplication.Model
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Please enter your username")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Please enter your password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
    }
}
