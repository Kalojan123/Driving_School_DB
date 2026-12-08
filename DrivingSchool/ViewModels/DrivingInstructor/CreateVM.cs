using Driving_School_DB.Enums;
using System.ComponentModel.DataAnnotations;

namespace DrivingSchool.ViewModels.DrivingInstructor
{
    public class CreateVM
    {
        [Required(ErrorMessage = "Name is required!")]
        [MaxLength(30, ErrorMessage = "Maximum 30 symbols!")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Invalid email!")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Phone number is required!")]
        [Phone(ErrorMessage = "Invalid phone number!")]
        public string PhoneNumber { get; set; }
<<<<<<< HEAD
        [Required(ErrorMessage = "Category is required!")]        
        public Categories Category { get; set; }
=======
        [Required(ErrorMessage = "Address is required!")]
        public string Address { get; set; }
        [Required(ErrorMessage = "Category is required!")]
        public Categories? Category { get; set; }
>>>>>>> 0913d1eadbfc2abc1cbf24024c2809c973001b07
    }
}
