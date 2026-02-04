using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Company.MVC.PL.Dtos
{
    public class EmployeeActionsDto
    {
        [Required(ErrorMessage = "Name is Required !")]
        public string Name { get; set; }
        [Range(22,60,ErrorMessage ="Enter number between 22 To 60")]
        public int? Age { get; set; }
        [DataType(DataType.EmailAddress,ErrorMessage ="Email is not valid")]
        public string Email { get; set; }
        [RegularExpression(@"[0-9]{1,3}-[a-zA-Z]{5,10}-[a-zA-Z]{4,10}-[a-zA-Z]{5,10}$",
            ErrorMessage = "Address Must be like 123-street-city-country")]
        public string Address { get; set; }
        [Phone]
        public string Phone { get; set; }
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        [DisplayName("Hiring Date")]
        public DateTime HiringDate { get; set; }
        [DisplayName("Date Of Create")]
        public DateTime CreateAt { get; set; }
        public int? WorkForId { get; set; }
        public IFormFile? Image { get; set; }
        public string? ImageName { get; set; }
    }
}
