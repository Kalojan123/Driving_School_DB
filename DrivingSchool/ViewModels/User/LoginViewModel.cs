using System.ComponentModel.DataAnnotations;

namespace DrivingSchool.ViewModels.User
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Enter username.")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Enter password.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
