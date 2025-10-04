using System.ComponentModel.DataAnnotations;

namespace Company.MVC.PL.Dtos
{
    public class SignUpDto
    {
        [Required(ErrorMessage = "UserName Is Required")]
        public string UserName{ get; set; }
        [Required( ErrorMessage = "FirstName Is Required" )]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "LastName Is Required")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password Is Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required(ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
        [Required(ErrorMessage = "You must agree to the terms.")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the terms.")]
        public bool IsAgree { get; set; }
      

    }
}
